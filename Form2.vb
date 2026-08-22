Imports System.IO.Ports
Imports System.Threading
Imports System.Threading.Tasks
Imports Microsoft.Office.Interop
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Configuration


Public Class Cyan_Psu
    Private testCancel As CancellationTokenSource
    Private isTesting As Boolean = False
    Private excelApp As Excel.Application = Nothing
    Private workbook As Excel.Workbook = Nothing
    Private worksheet As Excel.Worksheet = Nothing

    Private currentFilePath As String = ""
    Private currentFileDate As String = ""
    Dim DMM As New SerialPort
    ' AFTER:
    Dim passed_tests As Integer = 0
    Dim failed_tests As Integer = 0
    Dim total_tests As Integer = 0

    Dim delaySec As Integer
    Dim Shift As String
    Private boardStartTime As DateTime
    Private boardEndTime As DateTime
    Private boardCycleSeconds As Integer
    Private loadingStartTime As DateTime
    Private testStartTime As DateTime
    Private testEndTime As DateTime

    Private loadingSeconds As Integer
    Private testingSeconds As Integer


    Private totalCycleTime As Double = 0
    Private completedBoards As Integer = 0
    Private avgCycleTime As Double = 0
    Private boardsPerHour As Double = 0
    Private expectedShiftOutput As Integer = 0

    Private Sub ConnectDMM()

        Try
            Dim dmmPort As String = ConfigurationManager.AppSettings("DMM_Port")
            Dim dmmBaud As Integer = Convert.ToInt32(ConfigurationManager.AppSettings("DMM_Baud"))
            If DMM.IsOpen Then DMM.Close()

            'DMM
            With DMM
                If .IsOpen Then .Close()
                .PortName = dmmPort
                .BaudRate = dmmBaud
                .Parity = Parity.None
                .DataBits = 8
                .StopBits = StopBits.One
                .Handshake = Handshake.None
                .NewLine = vbLf
                .ReadTimeout = 8000
                .WriteTimeout = 5000
                .DtrEnable = True
                .RtsEnable = True
                .Open()
            End With

            DMM.DiscardInBuffer()
            DMM.DiscardOutBuffer()

        Catch ex As Exception
            MessageBox.Show("DMM Connection Failed: " & ex.Message)
            Application.Exit()
        End Try
        'InitExcel()
    End Sub
    Private ReadOnly dmmLock As New Object
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add(1)
        ComboBox1.Items.Add(2)
        ComboBox1.Items.Add(3)
        ComboBox1.Items.Add(5)
        ComboBox1.Items.Add(6)
        ComboBox1.Items.Add(7)
        ComboBox1.Items.Add(10)

        ConnectDMM()

        If Not DMM.IsOpen Then
            MessageBox.Show("DMM not detected on COM3. Please check USB cable and restart software.")
            btn_wob.Enabled = False
            btn_wb.Enabled = False
            btn_report_save.Enabled = False
            Application.Exit()
        Else
            btn_wob.Enabled = True
            btn_wb.Enabled = False
            btn_report_save.Enabled = False
        End If

        DMM.DtrEnable = True
        DMM.RtsEnable = True

        ComboBox1.SelectedIndex = -1 ' default

        lbl_login_time.Text = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")
        lbl_user_id.Text = Form1.User_id
        lbl_user_name.Text = Form1.user_name
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox1.Select()
        setup_gridview()
        setup_testcase()

        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
    End Sub

    Private Async Function waitSeconds(seconds As Integer, token As CancellationToken) As Task

        Dim stepMs As Integer = 100
        Dim totalMs As Integer = seconds * 1000
        Dim elapsed As Integer = 0

        While elapsed < totalMs

            token.ThrowIfCancellationRequested()

            Await Task.Delay(stepMs, token)

            elapsed += stepMs

        End While

    End Function

    Private Function ReadVoltage(token As CancellationToken) As Double

        SyncLock dmmLock

            If Not DMM.IsOpen Then
                Throw New Exception("DMM Disconnected")
            End If

            DMM.DiscardInBuffer()

            DMM.WriteLine("MEAS:VOLT?")

            Dim response As String = DMM.ReadLine()

            If String.IsNullOrWhiteSpace(response) Then
                Throw New Exception("No data from DMM")
            End If

            Return Double.Parse(response.Trim(), Globalization.CultureInfo.InvariantCulture)

        End SyncLock

    End Function

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs)

        If e.KeyCode = Keys.Enter Then
            TextBox1.Enabled = False
            If TextBox1.Text.Trim() = "" Then
                MessageBox.Show("Field cannot be empty", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                e.SuppressKeyPress = True
                TextBox1.Focus()
            Else
                boardStartTime = DateTime.Now
                loadingStartTime = DateTime.Now
                boardStartTime = DateTime.Now
                TextBox2.Focus()
                e.SuppressKeyPress = True
            End If
        End If
    End Sub

    Private Sub TextBox2_KeyDown(sender As Object, e As KeyEventArgs)

        If e.KeyCode = Keys.Enter Then
            TextBox2.Enabled = False
            If TextBox2.Text.Trim() = "" Then
                MessageBox.Show("Field cannot be empty", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                e.SuppressKeyPress = True
                TextBox2.Focus()
            Else
                TextBox3.Focus()
                e.SuppressKeyPress = True
            End If
        End If
    End Sub

    Private Sub TextBox3_KeyDown(sender As Object, e As KeyEventArgs)

        If e.KeyCode = Keys.Enter Then
            TextBox3.Enabled = False
            If TextBox3.Text.Trim() = "" Then
                MessageBox.Show("Field cannot be empty", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                e.SuppressKeyPress = True
                TextBox3.Focus()
            Else
                TextBox4.Focus()
                e.SuppressKeyPress = True
            End If
        End If
    End Sub

    Private Sub TextBox4_KeyDown(sender As Object, e As KeyEventArgs)

        If e.KeyCode = Keys.Enter Then
            TextBox4.Enabled = False
            If TextBox4.Text.Trim() = "" Then
                MessageBox.Show("Field cannot be empty", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                e.SuppressKeyPress = True
                TextBox4.Focus()
            Else
                'Button1.Focus()
                ComboBox1.Select()
                e.SuppressKeyPress = True
            End If
        End If
    End Sub

    Private Sub ComboBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox1.KeyDown
        ComboBox1.Enabled = False
        btn_wob.Select()
    End Sub

    Private Sub setup_gridview()
        table_1.Rows.Add(27)
        For i As Integer = 0 To 26
            table_1.Rows(i).Cells(0).Value = (i + 1).ToString()
        Next
    End Sub

    Private Sub setup_testcase()
        table_1.Rows(0).Cells(1).Value = "VOLTAGE TESTING WITHOUT BATTERY@230 AC"
        table_1.Rows(1).Cells(1).Value = "230 AC"
        table_1.Rows(2).Cells(1).Value = "230 AC"
        table_1.Rows(3).Cells(1).Value = "230 AC"
        table_1.Rows(4).Cells(1).Value = "230 AC"
        table_1.Rows(5).Cells(1).Value = "230 AC"

        table_1.Rows(0).Cells(2).Value = "J1 Voltage@230V AC"
        table_1.Rows(1).Cells(2).Value = "J1G Voltage@230V AC"
        table_1.Rows(2).Cells(2).Value = "TEMPERATURE EVENT VOLTAGE@ J1E @230V AC"
        table_1.Rows(3).Cells(2).Value = "BATTERY EVENT VOLTAGE@J1E@230V AC"
        table_1.Rows(4).Cells(2).Value = "MAINS EVENT VOLTAGE@J1E@230V AC"
        table_1.Rows(5).Cells(2).Value = "THERMISTER ASSEMBLY AT ROOM TEMP.@J1A@230V AC"

        table_1.Rows(0).Cells(3).Value = "11"
        table_1.Rows(1).Cells(3).Value = "4.8"
        table_1.Rows(2).Cells(3).Value = "4.7"
        table_1.Rows(3).Cells(3).Value = "0"
        table_1.Rows(4).Cells(3).Value = "4.7"
        table_1.Rows(5).Cells(3).Value = "1.8"

        table_1.Rows(0).Cells(4).Value = "12.2"
        table_1.Rows(1).Cells(4).Value = "5.2"
        table_1.Rows(2).Cells(4).Value = "4.9"
        table_1.Rows(3).Cells(4).Value = "0"
        table_1.Rows(4).Cells(4).Value = "4.8"
        table_1.Rows(5).Cells(4).Value = "2.0"


        table_1.Rows(6).Cells(1).Value = "440 AC"
        table_1.Rows(7).Cells(1).Value = "440 AC"
        table_1.Rows(8).Cells(1).Value = "440 AC"
        table_1.Rows(9).Cells(1).Value = "440 AC"
        table_1.Rows(10).Cells(1).Value = "440 AC"
        table_1.Rows(11).Cells(1).Value = "VOLTAGE TESTING WITHOUT BATTERY@440 AC"

        table_1.Rows(6).Cells(2).Value = "J1 Voltage@440V AC"
        table_1.Rows(7).Cells(2).Value = "J1G Voltage@440V AC"
        table_1.Rows(8).Cells(2).Value = "TEMPERATURE EVENT VOLTAGE@ J1E @440V AC"
        table_1.Rows(9).Cells(2).Value = "BATTERY EVENT VOLTAGE@J1E@440V AC"
        table_1.Rows(10).Cells(2).Value = "MAINS EVENT VOLTAGE@J1E@440V AC"
        table_1.Rows(11).Cells(2).Value = "THERMISTER ASSEMBLY AT ROOM TEMP.@J1A@440V AC"

        table_1.Rows(6).Cells(3).Value = "0"
        table_1.Rows(7).Cells(3).Value = "0"
        table_1.Rows(8).Cells(3).Value = "0"
        table_1.Rows(9).Cells(3).Value = "0"
        table_1.Rows(10).Cells(3).Value = "0"
        table_1.Rows(11).Cells(3).Value = "0"

        table_1.Rows(6).Cells(4).Value = "0"
        table_1.Rows(7).Cells(4).Value = "0"
        table_1.Rows(8).Cells(4).Value = "0"
        table_1.Rows(9).Cells(4).Value = "0"
        table_1.Rows(10).Cells(4).Value = "0"
        table_1.Rows(11).Cells(4).Value = "0"



        table_1.Rows(12).Cells(1).Value = "VOLTAGE TESTING WITH BATTERY@230 AC"
        table_1.Rows(13).Cells(1).Value = "230 AC"
        table_1.Rows(14).Cells(1).Value = "230 AC"
        table_1.Rows(15).Cells(1).Value = "230 AC"
        table_1.Rows(16).Cells(1).Value = "230 AC"
        table_1.Rows(17).Cells(1).Value = "230 AC"

        table_1.Rows(12).Cells(2).Value = "J1 Voltage@230V AC"
        table_1.Rows(13).Cells(2).Value = "J1G Voltage@230V AC"
        table_1.Rows(14).Cells(2).Value = "TEMPERATURE EVENT VOLTAGE@ J1E @230V AC"
        table_1.Rows(15).Cells(2).Value = "BATTERY EVENT VOLTAGE@J1E@230V AC"
        table_1.Rows(16).Cells(2).Value = "MAINS EVENT VOLTAGE@J1E@230V AC"
        table_1.Rows(17).Cells(2).Value = "THERMISTER ASSEMBLY AT ROOM TEMP.@J1A@230V AC"

        table_1.Rows(12).Cells(3).Value = "11"
        table_1.Rows(13).Cells(3).Value = "4.8"
        table_1.Rows(14).Cells(3).Value = "4.7"
        table_1.Rows(15).Cells(3).Value = "0"
        table_1.Rows(16).Cells(3).Value = "4.7"
        table_1.Rows(17).Cells(3).Value = "1.8"

        table_1.Rows(12).Cells(4).Value = "12.2"
        table_1.Rows(13).Cells(4).Value = "5.2"
        table_1.Rows(14).Cells(4).Value = "4.9"
        table_1.Rows(15).Cells(4).Value = "0"
        table_1.Rows(16).Cells(4).Value = "4.8"
        table_1.Rows(17).Cells(4).Value = "2.0"


        table_1.Rows(18).Cells(1).Value = "440 AC"
        table_1.Rows(19).Cells(1).Value = "440 AC"
        table_1.Rows(20).Cells(1).Value = "440 AC"
        table_1.Rows(21).Cells(1).Value = "440 AC"
        table_1.Rows(22).Cells(1).Value = "440 AC"
        table_1.Rows(23).Cells(1).Value = "VOLTAGE TESTING WITH BATTERY@440 AC"

        table_1.Rows(18).Cells(2).Value = "J1 Voltage@440V AC"
        table_1.Rows(19).Cells(2).Value = "J1G Voltage@440V AC"
        table_1.Rows(20).Cells(2).Value = "TEMPERATURE EVENT VOLTAGE@ J1E @440V AC"
        table_1.Rows(21).Cells(2).Value = "BATTERY EVENT VOLTAGE@J1E@440V AC"
        table_1.Rows(22).Cells(2).Value = "MAINS EVENT VOLTAGE@J1E@440V AC"
        table_1.Rows(23).Cells(2).Value = "THERMISTER ASSEMBLY AT ROOM TEMP.@J1A@440V AC"

        table_1.Rows(18).Cells(3).Value = "0"
        table_1.Rows(19).Cells(3).Value = "0"
        table_1.Rows(20).Cells(3).Value = "0"
        table_1.Rows(21).Cells(3).Value = "0"
        table_1.Rows(22).Cells(3).Value = "0"
        table_1.Rows(23).Cells(3).Value = "0"

        table_1.Rows(18).Cells(4).Value = "0"
        table_1.Rows(19).Cells(4).Value = "0"
        table_1.Rows(20).Cells(4).Value = "0"
        table_1.Rows(21).Cells(4).Value = "0"
        table_1.Rows(22).Cells(4).Value = "0"
        table_1.Rows(23).Cells(4).Value = "0"


        table_1.Rows(24).Cells(2).Value = "Cellular test 100% on SIM1"
        table_1.Rows(25).Cells(2).Value = "Cellular test 100% on SIM2"
        table_1.Rows(26).Cells(2).Value = "Ethernet test 100% of daily production"

        table_1.Rows(24).Cells(3).Value = "-"
        table_1.Rows(25).Cells(3).Value = "-"
        table_1.Rows(26).Cells(3).Value = "-"
        table_1.Rows(24).Cells(4).Value = "-"
        table_1.Rows(25).Cells(4).Value = "-"
        table_1.Rows(26).Cells(4).Value = "-"

    End Sub

    Private Sub SafeUI(action As Action)
        If Me.InvokeRequired Then
            Me.Invoke(action)
        Else
            action()
        End If
    End Sub
    Private Function GetShiftByTime() As String
        Dim currentTime As TimeSpan = DateTime.Now.TimeOfDay

        If currentTime >= New TimeSpan(6, 0, 0) AndAlso currentTime < New TimeSpan(14, 0, 0) Then
            Return "A"
        ElseIf currentTime >= New TimeSpan(14, 0, 0) AndAlso currentTime < New TimeSpan(22, 0, 0) Then
            Return "B"
        Else
            Return "C"
        End If
    End Function

    Private Async Sub btn_wob_Click(sender As Object, e As EventArgs) Handles btn_wob.Click
        testStartTime = DateTime.Now
        loadingSeconds = CInt((testStartTime - loadingStartTime).TotalSeconds)
        If isTesting Then Exit Sub

        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or ComboBox1.SelectedItem Is Nothing Then
            MessageBox.Show("Please fill all fields and select delay")
            Exit Sub
        End If

        isTesting = True
        testCancel = New CancellationTokenSource()

        btn_wob.Enabled = False
        btn_wb.Enabled = False
        btn_report_save.Enabled = False


        Dim selectedDelay As Integer



        Try

            If Not Integer.TryParse(ComboBox1.SelectedItem.ToString(), selectedDelay) Then
                MessageBox.Show("Invalid delay selected")
                Return
            End If

            Await Task.Run(Sub() test_case_without_battery(testCancel.Token, selectedDelay))
        Catch ex As OperationCanceledException
            MessageBox.Show("Test Stopped by Operator")
        End Try





        btn_wb.Enabled = True
        isTesting = False


    End Sub

    Public Sub testcase_result(table As DataGridView, row_number As Integer, measured_Value As Double)

        Dim r As Integer = CInt(row_number)

        SafeUI(Sub()
                   table.Rows(r).Cells(5).Value = measured_Value.ToString("F2") & "V"
               End Sub)

        Dim obs As Double = Double.Parse(table.Rows(r).Cells(5).Value.ToString().Replace("V", ""), Globalization.CultureInfo.InvariantCulture)
        Dim min As Double = Val(table.Rows(r).Cells(3).Value)
        Dim max As Double = Val(table.Rows(r).Cells(4).Value)

        If (obs < min) Or (obs > max) Then

            SafeUI(Sub()
                       For i As Integer = 0 To 6
                           table.Rows(r).Cells(i).Style.BackColor = Color.MistyRose
                       Next
                       table.Rows(r).Cells(6).Value = "FAIL"
                   End Sub)

        Else

            SafeUI(Sub()
                       For i As Integer = 0 To 6
                           table.Rows(r).Cells(i).Style.BackColor = Color.PaleGreen
                       Next
                       table.Rows(r).Cells(6).Value = "PASS"
                   End Sub)

        End If

    End Sub

    Private Sub CheckCancel(token As CancellationToken)
        If token.IsCancellationRequested Then
            Throw New OperationCanceledException(token)
        End If
    End Sub

    Private Sub test_case_without_battery(token As CancellationToken, delay As Integer)
        Try

            DMM.DiscardInBuffer()
            DMM.DiscardOutBuffer()

            If Not DMM.IsOpen Then
                SafeUI(Sub() MessageBox.Show("DMM Not Connected"))
                Exit Sub
            End If

            ' Configure meter once
            DMM.WriteLine("CONF:VOLT:DC AUTO")
            Task.Delay(delay * 1000).Wait()

            For row As Integer = 0 To 11
                Dim r As Integer = row
                CheckCancel(token)

                Task.Delay(delay * 1000).Wait()

                CheckCancel(token)



                Dim value As Double = ReadVoltage(token)

                SafeUI(Sub()
                           table_1.CurrentCell = table_1.Rows(r).Cells(0)
                       End Sub)

                testcase_result(table_1, r, value)

            Next

            SafeUI(Sub()
                       btn_wb.Visible = True
                       btn_wob.Visible = False
                   End Sub)

        Catch ex As OperationCanceledException
            SafeUI(Sub()
                       MessageBox.Show("Test Stopped")
                   End Sub)

        Catch ex As Exception
            SafeUI(Sub()
                       MessageBox.Show("Measurement Error: " & ex.Message)
                   End Sub)
        End Try

    End Sub

    Private Async Sub btn_wb_Click(sender As Object, e As EventArgs) Handles btn_wb.Click
        testEndTime = DateTime.Now
        testingSeconds = CInt((testEndTime - testStartTime).TotalSeconds)
        If isTesting Then Exit Sub

        isTesting = True
        testCancel = New CancellationTokenSource()

        btn_wb.Enabled = False
        Dim selectedDelay As Integer
        Try

            If Not Integer.TryParse(ComboBox1.SelectedItem.ToString(), selectedDelay) Then
                MessageBox.Show("Invalid delay selected")
                Return
            End If

            Await Task.Run(Sub() test_case_with_battery(testCancel.Token, selectedDelay))
        Catch ex As OperationCanceledException
            MessageBox.Show("Test Stopped by Operator")
        End Try


        btn_wb.Enabled = True
        btn_report_save.Enabled = True
        isTesting = False
        GroupBox3.Visible = True
        GroupBox4.Visible = True
        GroupBox5.Visible = True


        btn_report_save.Select()

    End Sub

    Private Sub test_case_with_battery(token As CancellationToken, delay As Integer)

        Try

            If Not DMM.IsOpen Then
                SafeUI(Sub() MessageBox.Show("DMM Not Connected"))
                Exit Sub
            End If

            DMM.DiscardInBuffer()
            DMM.DiscardOutBuffer()

            ' meter already configured in previous test but we set again for safety
            DMM.WriteLine("CONF:VOLT:DC AUTO")
            Task.Delay(delay * 1000).Wait()

            ' rows 12 to 23 are battery test rows
            For row As Integer = 12 To 23
                Dim r As Integer = row
                CheckCancel(token)

                Task.Delay(delay * 1000).Wait()

                CheckCancel(token)


                'DMM.DiscardInBuffer()
                'DMM.ReadExisting()
                'DMM.WriteLine("MEAS:VOLT?")
                'Dim response As String = DMM.ReadLine()
                'Dim value As Double = Double.Parse(response.Trim(), Globalization.CultureInfo.InvariantCulture)
                Dim value As Double = ReadVoltage(token)

                SafeUI(Sub()
                           table_1.CurrentCell = table_1.Rows(r).Cells(0)
                       End Sub)

                testcase_result(table_1, r, value)

            Next

            SafeUI(Sub()
                       GroupBox3.Visible = True
                       GroupBox4.Visible = True
                       GroupBox5.Visible = True
                       btn_report_save.Visible = True
                       btn_wb.Visible = False
                   End Sub)

        Catch ex As OperationCanceledException
            SafeUI(Sub()
                       MessageBox.Show("Battery Test Stopped")
                   End Sub)

        Catch ex As TimeoutException
            SafeUI(Sub()
                       MessageBox.Show("DMM Timeout. Check USB Cable or Power")
                   End Sub)

        Catch ex As Exception
            SafeUI(Sub()
                       MessageBox.Show("Measurement Error: " & ex.Message)
                   End Sub)
        End Try

    End Sub

    Private Sub RadioButton6_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton6.CheckedChanged
        If RadioButton6.Checked Then
            txt_sim1.Text = "PASS"
            table_1.CurrentCell = table_1.Rows(24).Cells(0)
            table_1.Rows(24).Cells(5).Value = "OK"
            table_1.Rows(24).Cells(6).Value = "PASS"
            'table_1.Rows(24).Cells(6).Style.BackColor = Color.PaleGreen
            For Each cell As DataGridViewCell In table_1.Rows(24).Cells
                cell.Style.BackColor = Color.PaleGreen
            Next
        Else
            txt_sim1.Text = ""
            table_1.Rows(24).Cells(6).Value = ""
            table_1.Rows(24).Cells(5).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(24).Cells
                cell.Style.BackColor = Color.White
            Next
        End If
    End Sub

    Private Sub RadioButton5_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton5.CheckedChanged
        If RadioButton5.Checked Then
            txt_sim1.Text = "FAIL"
            table_1.CurrentCell = table_1.Rows(24).Cells(0)
            table_1.Rows(24).Cells(5).Value = "NOT OK"
            table_1.Rows(24).Cells(6).Value = "FAIL"
            For Each cell As DataGridViewCell In table_1.Rows(24).Cells
                cell.Style.BackColor = Color.IndianRed
            Next
        Else
            txt_sim1.Text = ""
            table_1.Rows(24).Cells(5).Value = ""
            table_1.Rows(24).Cells(6).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(24).Cells
                cell.Style.BackColor = Color.White
            Next
        End If
    End Sub

    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        If RadioButton4.Checked Then
            txt_sim2.Text = "PASS"
            table_1.CurrentCell = table_1.Rows(25).Cells(0)
            table_1.Rows(25).Cells(5).Value = "OK"
            table_1.Rows(25).Cells(6).Value = "PASS"
            For Each cell As DataGridViewCell In table_1.Rows(25).Cells
                cell.Style.BackColor = Color.PaleGreen
            Next
        Else
            txt_sim2.Text = ""
            table_1.Rows(25).Cells(5).Value = ""
            table_1.Rows(25).Cells(6).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(25).Cells
                cell.Style.BackColor = Color.White
            Next
        End If
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        If RadioButton3.Checked Then
            txt_sim2.Text = "FAIL"
            table_1.CurrentCell = table_1.Rows(25).Cells(0)
            table_1.Rows(25).Cells(5).Value = "NOT OK"
            table_1.Rows(25).Cells(6).Value = "FAIL"
            'table_1.Rows(25).Cells(6).Style.BackColor = Color.IndianRed
            For Each cell As DataGridViewCell In table_1.Rows(25).Cells
                cell.Style.BackColor = Color.IndianRed
            Next
        Else
            txt_sim2.Text = ""
            table_1.Rows(25).Cells(6).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(25).Cells
                cell.Style.BackColor = Color.White
            Next
        End If
    End Sub

    Private Sub txt_sim1_TextChanged(sender As Object, e As EventArgs) Handles txt_sim1.TextChanged
        If txt_sim1.Text = "PASS" Then
            RadioButton6.Checked = True
            txt_sim1.BackColor = Color.LimeGreen
        ElseIf txt_sim1.Text = "FAIL" Then
            RadioButton5.Checked = True
            txt_sim1.BackColor = Color.IndianRed
        Else
            RadioButton4.Checked = False
            txt_sim1.BackColor = Color.White
        End If
    End Sub

    Private Sub txt_sim2_TextChanged(sender As Object, e As EventArgs) Handles txt_sim2.TextChanged
        If txt_sim2.Text = "PASS" Then
            RadioButton4.Checked = True
            txt_sim2.BackColor = Color.LimeGreen
        ElseIf txt_sim2.Text = "FAIL" Then
            RadioButton3.Checked = True
            txt_sim2.BackColor = Color.IndianRed
        Else
            RadioButton3.Checked = False
            txt_sim2.BackColor = Color.White
        End If
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then
            txt_ethernat.Text = "PASS"
            table_1.CurrentCell = table_1.Rows(26).Cells(0)
            table_1.Rows(26).Cells(5).Value = "OK"
            table_1.Rows(26).Cells(6).Value = "PASS"
            'table_1.Rows(26).Cells(6).Style.BackColor = Color.PaleGreen
            For Each cell As DataGridViewCell In table_1.Rows(26).Cells
                cell.Style.BackColor = Color.PaleGreen
            Next
        Else
            txt_ethernat.Text = ""
            table_1.Rows(26).Cells(5).Value = ""
            table_1.Rows(26).Cells(6).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(26).Cells
                cell.Style.BackColor = Color.White
            Next
        End If
        ' final_result()
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked Then
            txt_ethernat.Text = "FAIL"
            table_1.CurrentCell = table_1.Rows(26).Cells(0)
            table_1.Rows(26).Cells(5).Value = "NOT OK"
            table_1.Rows(26).Cells(6).Value = "FAIL"
            For Each cell As DataGridViewCell In table_1.Rows(26).Cells
                cell.Style.BackColor = Color.IndianRed
            Next
            ' final_result()
        Else
            txt_ethernat.Text = ""
            table_1.Rows(26).Cells(6).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(26).Cells
                cell.Style.BackColor = Color.White
            Next
        End If

    End Sub

    Private Sub txt_ethernat_TextChanged(sender As Object, e As EventArgs) Handles txt_ethernat.TextChanged
        If txt_ethernat.Text = "PASS" Then
            RadioButton1.Checked = True
            txt_ethernat.BackColor = Color.LimeGreen
        ElseIf txt_ethernat.Text = "FAIL" Then
            RadioButton2.Checked = True
            txt_ethernat.BackColor = Color.IndianRed
        Else
            RadioButton2.Checked = False
            txt_ethernat.BackColor = Color.White
        End If
    End Sub


    Private Sub btn_stop_Click(sender As Object, e As EventArgs) Handles btn_stop.Click
        If isTesting AndAlso testCancel IsNot Nothing Then
            testCancel.Cancel()
        End If
    End Sub

    Private Sub btn_report_save_Click(sender As Object, e As EventArgs) Handles btn_report_save.Click
        boardEndTime = DateTime.Now
        boardCycleSeconds = CInt((boardEndTime - boardStartTime).TotalSeconds)
        completedBoards += 1
        totalCycleTime += boardCycleSeconds

        avgCycleTime = totalCycleTime / completedBoards

        If avgCycleTime > 0 Then
            boardsPerHour = 3600 / avgCycleTime
        Else
            boardsPerHour = 0
        End If


        expectedShiftOutput = CInt(boardsPerHour * 8)


        Dim utilization As Double = 0

        If boardCycleSeconds > 0 Then
            utilization = (testingSeconds / boardCycleSeconds) * 100
        End If






        final_result()
        'export_to_excel()
        export_to_csv()


    End Sub
    Public Sub final_result()
        If table_1.Rows(0).Cells(6).Value = "PASS" AndAlso
           table_1.Rows(1).Cells(6).Value = "PASS" AndAlso
           table_1.Rows(2).Cells(6).Value = "PASS" AndAlso
              table_1.Rows(3).Cells(6).Value = "PASS" AndAlso
                table_1.Rows(4).Cells(6).Value = "PASS" AndAlso
                    table_1.Rows(5).Cells(6).Value = "PASS" AndAlso
                        table_1.Rows(6).Cells(6).Value = "PASS" AndAlso
                        table_1.Rows(7).Cells(6).Value = "PASS" AndAlso
                            table_1.Rows(8).Cells(6).Value = "PASS" AndAlso
                            table_1.Rows(9).Cells(6).Value = "PASS" AndAlso
                                table_1.Rows(10).Cells(6).Value = "PASS" AndAlso
                                table_1.Rows(11).Cells(6).Value = "PASS" AndAlso
                                    table_1.Rows(12).Cells(6).Value = "PASS" AndAlso
                                    table_1.Rows(13).Cells(6).Value = "PASS" AndAlso
                                        table_1.Rows(14).Cells(6).Value = "PASS" AndAlso
                                        table_1.Rows(15).Cells(6).Value = "PASS" AndAlso
                                            table_1.Rows(16).Cells(6).Value = "PASS" AndAlso
                                            table_1.Rows(17).Cells(6).Value = "PASS" AndAlso
                                                table_1.Rows(18).Cells(6).Value = "PASS" AndAlso
                                                table_1.Rows(19).Cells(6).Value = "PASS" AndAlso
                                                    table_1.Rows(20).Cells(6).Value = "PASS" AndAlso
                                                    table_1.Rows(21).Cells(6).Value = "PASS" AndAlso
                                                        table_1.Rows(22).Cells(6).Value = "PASS" AndAlso
                                                        table_1.Rows(23).Cells(6).Value = "PASS" AndAlso
                                                        table_1.Rows(24).Cells(6).Value = "PASS" AndAlso
                                                        table_1.Rows(25).Cells(6).Value = "PASS" AndAlso
                                                        table_1.Rows(26).Cells(6).Value = "PASS" Then
            lbl_status.Text = "PASS"
            lbl_status.BackColor = Color.LimeGreen
            passed_tests += 1
            lbl_pass.Text = passed_tests.ToString()
        Else
            lbl_status.Text = "FAIL"
            lbl_status.BackColor = Color.IndianRed
            failed_tests += 1
            lbl_fail.Text = failed_tests.ToString()
        End If
        lbl_total.Text = (passed_tests + failed_tests).ToString()
    End Sub

    Private Sub export_to_csv()

        Try
            ' ---------- Folder ----------
            Dim baseFolder As String = "C:\Box_Assembly_Reports"

            If Not Directory.Exists(baseFolder) Then
                Directory.CreateDirectory(baseFolder)
            End If

            Dim todayDate As String = DateTime.Today.ToString("yyyy-MM-dd")
            Dim dateFolder As String = Path.Combine(baseFolder, todayDate)

            If Not Directory.Exists(dateFolder) Then
                Directory.CreateDirectory(dateFolder)
            End If

            Dim filePath As String = Path.Combine(dateFolder, "Box_Assembly_Test_Reports.csv")

            ' ---------- HEADER CREATION ----------
            If Not File.Exists(filePath) Then

                Dim header As String =
"SNo,DateTime,Shift,Operator,PS Serial No,RF Serial No,EUI No,Production Pack No," &
"WOB230_J2,WOB230_J1G,WOB230_TEMP_EVENT,WOB230_BATT_EVENT,WOB230_MAINS_EVENT,WOB230_THERMISTER," &
"WOB440_J2,WOB440_J1G,WOB440_TEMP_EVENT,WOB440_BATT_EVENT,WOB440_MAINS_EVENT,WOB440_THERMISTER," &
"WBAT230_J2,WBAT230_J1G,WBAT230_TEMP_EVENT,WBAT230_BATT_EVENT,WBAT230_MAINS_EVENT,WBAT230_THERMISTER," &
"WBAT440_J2,WBAT440_J1G,WBAT440_TEMP_EVENT,WBAT440_BATT_EVENT,WBAT440_MAINS_EVENT,WBAT440_THERMISTER," &
"SIM1,SIM2,Ethernet,FinalStatus,LoadingSec,TestingSec,CycleSec"

                File.WriteAllText(filePath, header & Environment.NewLine)

            End If


            ' ---------- DATA LINE ----------
            Dim line As String = ""

            ' Basic info
            line &= completedBoards & ","
            line &= DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") & ","
            line &= GetShiftByTime() & ","
            line &= lbl_user_id.Text & "_" & lbl_user_name.Text & ","
            line &= TextBox1.Text & ","
            line &= TextBox2.Text & ","
            line &= TextBox3.Text & ","
            line &= TextBox4.Text & ","

            ' 24 voltage readings
            For r As Integer = 0 To 23

                Dim val As String = ""

                If table_1.Rows(r).Cells(5).Value IsNot Nothing Then
                    val = table_1.Rows(r).Cells(5).Value.ToString()
                    val = val.Replace("V", "")
                End If

                line &= val & ","

            Next

            ' Functional tests
            line &= txt_sim1.Text & ","
            line &= txt_sim2.Text & ","
            line &= txt_ethernat.Text & ","
            line &= lbl_status.Text & ","

            ' Cycle time data
            line &= loadingSeconds & ","
            line &= testingSeconds & ","
            line &= boardCycleSeconds

            ' ---------- WRITE ----------
            File.AppendAllText(filePath, line & Environment.NewLine)

        Catch ex As Exception
            MessageBox.Show("CSV Write Failed: " & ex.Message)
        End Try

        next_board()

    End Sub



    Private Sub next_board()
        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()

        txt_sim1.Clear()
        txt_sim2.Clear()
        txt_ethernat.Clear()
        lbl_status.Text = ""
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        RadioButton3.Checked = False
        RadioButton4.Checked = False
        RadioButton5.Checked = False
        RadioButton6.Checked = False
        btn_report_save.Visible = False
        btn_wob.Enabled = True
        btn_wob.Visible = True
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False

        table_1.Rows.Clear()
        setup_gridview()
        setup_testcase()
        TextBox1.Select()
    End Sub

    'Private Async Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Try
    '        ConnectDMM()

    '        For i As Integer = 1 To 20

    '            DMM.WriteLine("MEAS:VOLT?")
    '            Dim response As String = DMM.ReadLine()

    '            MessageBox.Show("Reading " & i & " = " & response)

    '            Await Task.Delay(1000)

    '        Next

    '    Catch ex As Exception
    '        MessageBox.Show("ERROR : " & ex.Message)
    '    End Try

    'End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim Mes As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Mes = DialogResult.No Then Exit Sub

        Try

            ' 1 Stop running test
            If isTesting AndAlso testCancel IsNot Nothing Then
                testCancel.Cancel()
                Thread.Sleep(500)
            End If

            ' 2 Close DMM serial port
            If DMM IsNot Nothing AndAlso DMM.IsOpen Then
                DMM.Close()
                DMM.Dispose()
            End If

        Catch ex As Exception
            MessageBox.Show("Error while closing hardware: " & ex.Message)
        End Try

        Application.Exit()
    End Sub

    Private Sub TextBox1_KeyDown_1(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown

    End Sub
End Class