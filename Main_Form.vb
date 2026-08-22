Imports System.IO
Imports System.IO.Ports
Imports System.Runtime.InteropServices
Imports System.Threading
Imports Microsoft.Office.Interop

Public Class Main_Form
    Dim DMM As New SerialPort
    Dim passed_tests As Byte = 0
    Dim failed_tests As Byte = 0
    Dim total_tests As Byte = 0
    Dim delaySec As Integer
    Dim Shift As String
    Dim voltage As Double
    Dim voltage1 As Double
    Dim voltage2 As Double
    Dim voltage3 As Double
    Dim voltage4 As Double
    Dim voltage5 As Double
    Dim voltage6 As Double
    Dim voltage7 As Double
    Dim voltage8 As Double
    Dim voltage9 As Double
    Dim voltage10 As Double
    Dim voltage11 As Double
    Dim voltage12 As Double
    Dim voltage13 As Double
    Dim voltage14 As Double
    Dim voltage15 As Double
    Dim voltage16 As Double
    Dim voltage17 As Double
    Dim voltage18 As Double
    Dim voltage19 As Double
    Dim voltage20 As Double
    Dim voltage21 As Double
    Dim voltage22 As Double
    Dim voltage23 As Double



    Private Sub Main_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add(1)
        ComboBox1.Items.Add(2)
        ComboBox1.Items.Add(3)
        ComboBox1.Items.Add(5)
        ComboBox1.Items.Add(6)
        ComboBox1.Items.Add(7)
        ComboBox1.Items.Add(10)

        Try

            With DMM
                .PortName = "COM3"
                .BaudRate = 115200
                .DataBits = 8
                .StopBits = StopBits.One
                .Parity = Parity.None
                .Handshake = Handshake.None
                .NewLine = vbCrLf
                .ReadTimeout = 3000
                .WriteTimeout = 3000
                .Open()
            End With
        Catch ex As Exception
            MessageBox.Show("COM Port Error: " & ex.Message)

            Application.Exit()
        End Try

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
        'btn_wb.Visible = False
        'btn_report_save.Visible = False

        'txt_sim1.ReadOnly = True
        'txt_sim2.ReadOnly = True
        'txt_ethernat.ReadOnly = True
        'RadioButton1.Enabled = False
        'RadioButton2.Enabled = False
        'RadioButton3.Enabled = False
        'RadioButton4.Enabled = False
        'RadioButton5.Enabled = False
        'RadioButton6.Enabled = False
        'txt_sim1.Enabled = False
        'txt_sim2.Enabled = False
        'txt_ethernat.Enabled = False



    End Sub

    Private Sub setup_gridview()
        table_1.Rows.Add(27)
        For i As Integer = 0 To 26
            table_1.Rows(i).Cells(0).Value = (i + 1).ToString()
        Next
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

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyCode <> Keys.NumPad0 And e.KeyCode <> Keys.NumPad1 And e.KeyCode <> Keys.NumPad2 And e.KeyCode <> Keys.NumPad3 And e.KeyCode <> Keys.NumPad4 And e.KeyCode <> Keys.NumPad5 And e.KeyCode <> Keys.NumPad6 And e.KeyCode <> Keys.NumPad7 And e.KeyCode <> Keys.NumPad8 And e.KeyCode <> Keys.NumPad9 And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Delete And e.KeyCode <> Keys.Back And e.KeyCode <> Keys.D0 And e.KeyCode <> Keys.D1 And e.KeyCode <> Keys.D2 And e.KeyCode <> Keys.D3 And e.KeyCode <> Keys.D4 And e.KeyCode <> Keys.D5 And e.KeyCode <> Keys.D6 And e.KeyCode <> Keys.D7 And e.KeyCode <> Keys.D8 And e.KeyCode <> Keys.D9 Then
            e.SuppressKeyPress = True
        Else
            e.SuppressKeyPress = False
        End If
        If e.KeyCode = Keys.Enter Then
            TextBox1.Enabled = False
            If TextBox1.Text.Trim() = "" Then
                MessageBox.Show("Field cannot be empty", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                e.SuppressKeyPress = True
                TextBox1.Focus()
            Else
                TextBox2.Focus()
                e.SuppressKeyPress = True
            End If
        End If
    End Sub

    Private Sub TextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox2.KeyDown
        If e.KeyCode <> Keys.NumPad0 And e.KeyCode <> Keys.NumPad1 And e.KeyCode <> Keys.NumPad2 And e.KeyCode <> Keys.NumPad3 And e.KeyCode <> Keys.NumPad4 And e.KeyCode <> Keys.NumPad5 And e.KeyCode <> Keys.NumPad6 And e.KeyCode <> Keys.NumPad7 And e.KeyCode <> Keys.NumPad8 And e.KeyCode <> Keys.NumPad9 And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Delete And e.KeyCode <> Keys.Back And e.KeyCode <> Keys.D0 And e.KeyCode <> Keys.D1 And e.KeyCode <> Keys.D2 And e.KeyCode <> Keys.D3 And e.KeyCode <> Keys.D4 And e.KeyCode <> Keys.D5 And e.KeyCode <> Keys.D6 And e.KeyCode <> Keys.D7 And e.KeyCode <> Keys.D8 And e.KeyCode <> Keys.D9 Then
            e.SuppressKeyPress = True
        Else
            e.SuppressKeyPress = False
        End If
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

    Private Sub TextBox3_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox3.KeyDown
        If e.KeyCode <> Keys.NumPad0 And e.KeyCode <> Keys.NumPad1 And e.KeyCode <> Keys.NumPad2 And e.KeyCode <> Keys.NumPad3 And e.KeyCode <> Keys.NumPad4 And e.KeyCode <> Keys.NumPad5 And e.KeyCode <> Keys.NumPad6 And e.KeyCode <> Keys.NumPad7 And e.KeyCode <> Keys.NumPad8 And e.KeyCode <> Keys.NumPad9 And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Delete And e.KeyCode <> Keys.Back And e.KeyCode <> Keys.D0 And e.KeyCode <> Keys.D1 And e.KeyCode <> Keys.D2 And e.KeyCode <> Keys.D3 And e.KeyCode <> Keys.D4 And e.KeyCode <> Keys.D5 And e.KeyCode <> Keys.D6 And e.KeyCode <> Keys.D7 And e.KeyCode <> Keys.D8 And e.KeyCode <> Keys.D9 Then
            e.SuppressKeyPress = True
        Else
            e.SuppressKeyPress = False
        End If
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

    Private Sub TextBox4_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox4.KeyDown
        If e.KeyCode <> Keys.NumPad0 And e.KeyCode <> Keys.NumPad1 And e.KeyCode <> Keys.NumPad2 And e.KeyCode <> Keys.NumPad3 And e.KeyCode <> Keys.NumPad4 And e.KeyCode <> Keys.NumPad5 And e.KeyCode <> Keys.NumPad6 And e.KeyCode <> Keys.NumPad7 And e.KeyCode <> Keys.NumPad8 And e.KeyCode <> Keys.NumPad9 And e.KeyCode <> Keys.Right And e.KeyCode <> Keys.Left And e.KeyCode <> Keys.Enter And e.KeyCode <> Keys.Delete And e.KeyCode <> Keys.Back And e.KeyCode <> Keys.D0 And e.KeyCode <> Keys.D1 And e.KeyCode <> Keys.D2 And e.KeyCode <> Keys.D3 And e.KeyCode <> Keys.D4 And e.KeyCode <> Keys.D5 And e.KeyCode <> Keys.D6 And e.KeyCode <> Keys.D7 And e.KeyCode <> Keys.D8 And e.KeyCode <> Keys.D9 Then
            e.SuppressKeyPress = True
        Else
            e.SuppressKeyPress = False
        End If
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_wob.Click
        'btn_wob.Enabled = False
        btn_wb.Visible = False
        btn_report_save.Visible = False
        If TextBox1.Text <> "" AndAlso TextBox2.Text <> "" AndAlso TextBox3.Text <> "" AndAlso TextBox4.Text <> "" AndAlso ComboBox1.SelectedItem IsNot Nothing Then
            ' All fields are filled, proceed with the test
        Else
            MessageBox.Show("Please fill in all fields and select a delay before starting the test.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox1.Enabled = True
            TextBox1.Enabled = True
            TextBox2.Enabled = True
            TextBox3.Enabled = True
            TextBox4.Enabled = True
            TextBox1.Clear()
            TextBox2.Clear()
            TextBox3.Clear()
            TextBox4.Clear()
            Exit Sub

        End If

        test_case_without_battery()

    End Sub
    '==============================Without Battery Test Case=============================
    Private Sub test_case_without_battery()
        If ComboBox1.SelectedItem IsNot Nothing AndAlso
   Integer.TryParse(ComboBox1.SelectedItem.ToString().Split(" "c)(0), delaySec) Then

            Thread.Sleep(delaySec * 1000)
        Else
            MessageBox.Show("Invalid delay selection")
            Exit Sub
        End If
        Try

            ' Clear buffers
            DMM.DiscardInBuffer()
            DMM.DiscardOutBuffer()
            If DMM.IsOpen Then
                DMM.WriteLine("CONF:VOLT:DC AUTO")
                Thread.Sleep(1000)



                DMM.WriteLine("MEAS:VOLT?")
                Dim response As String = DMM.ReadLine()
                voltage = Double.Parse(response.Trim())
                table_1.CurrentCell = table_1.Rows(0).Cells(0)                  'focus on first row
                testcase_result(1, table_1, 0, voltage.ToString("F2") & "V")

                '============delay between measurements==========
                Thread.Sleep(delaySec * 1000)
                '=================================

                DMM.WriteLine("MEAS:VOLT?")
                Dim response1 As String = DMM.ReadLine()
                voltage1 = Double.Parse(response1.Trim())
                table_1.CurrentCell = table_1.Rows(1).Cells(0)                          'focus on second row
                testcase_result(1, table_1, 1, voltage1.ToString("F2") & "V")


                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response2 As String = DMM.ReadLine()
                voltage2 = Double.Parse(response2.Trim())
                table_1.CurrentCell = table_1.Rows(2).Cells(0)                          'focus on third row
                testcase_result(1, table_1, 2, voltage2.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response3 As String = DMM.ReadLine()
                voltage3 = Double.Parse(response3.Trim())
                table_1.CurrentCell = table_1.Rows(3).Cells(0)                          'focus on fourth row
                testcase_result(1, table_1, 3, voltage3.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response4 As String = DMM.ReadLine()
                voltage4 = Double.Parse(response4.Trim())
                table_1.CurrentCell = table_1.Rows(4).Cells(0)                          'focus on fifth row
                testcase_result(1, table_1, 4, voltage4.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response5 As String = DMM.ReadLine()
                voltage5 = Double.Parse(response5.Trim())
                table_1.CurrentCell = table_1.Rows(5).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 5, voltage5.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response6 As String = DMM.ReadLine()
                voltage6 = Double.Parse(response6.Trim())
                table_1.CurrentCell = table_1.Rows(6).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 6, voltage6.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response7 As String = DMM.ReadLine()
                voltage7 = Double.Parse(response7.Trim())
                table_1.CurrentCell = table_1.Rows(7).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 7, voltage7.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response8 As String = DMM.ReadLine()
                voltage8 = Double.Parse(response8.Trim())
                table_1.CurrentCell = table_1.Rows(8).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 8, voltage8.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response9 As String = DMM.ReadLine()
                voltage9 = Double.Parse(response9.Trim())
                table_1.CurrentCell = table_1.Rows(9).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 9, voltage9.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response10 As String = DMM.ReadLine()
                voltage10 = Double.Parse(response10.Trim())
                table_1.CurrentCell = table_1.Rows(10).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 10, voltage10.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)

                DMM.WriteLine("MEAS:VOLT?")
                Dim response11 As String = DMM.ReadLine()
                voltage11 = Double.Parse(response11.Trim())
                table_1.CurrentCell = table_1.Rows(11).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 11, voltage11.ToString("F2") & "V")



                btn_wb.Visible = True
                btn_wob.Visible = False
            End If
        Catch ex As Exception
            MessageBox.Show("Error during measurement: " & ex.Message)
        End Try
    End Sub


    '=========================with Battery Test Case=========================

    Private Sub test_case_with_battery()
        ' Similar implementation as test_case but for battery tests
        Try

            ' Clear buffers
            DMM.DiscardInBuffer()
            DMM.DiscardOutBuffer()
            If DMM.IsOpen Then
                'DMM.WriteLine("CONF:VOLT:DC AUTO")
                'Thread.Sleep(500)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response12 As String = DMM.ReadLine()
                voltage12 = Double.Parse(response12.Trim())
                table_1.CurrentCell = table_1.Rows(12).Cells(0)                  'focus on first row
                testcase_result(1, table_1, 12, voltage12.ToString("F2") & "V")
                '============delay between measurements==========
                Thread.Sleep(delaySec * 1000)
                ''=================================

                DMM.WriteLine("MEAS:VOLT?")
                Dim response13 As String = DMM.ReadLine()
                voltage13 = Double.Parse(response13.Trim())
                table_1.CurrentCell = table_1.Rows(13).Cells(0)                          'focus on second row
                testcase_result(1, table_1, 13, voltage13.ToString("F2") & "V")


                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response14 As String = DMM.ReadLine()
                voltage14 = Double.Parse(response14.Trim())
                table_1.CurrentCell = table_1.Rows(14).Cells(0)                          'focus on third row
                testcase_result(1, table_1, 14, voltage14.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response15 As String = DMM.ReadLine()
                voltage15 = Double.Parse(response15.Trim())
                table_1.CurrentCell = table_1.Rows(15).Cells(0)                          'focus on fourth row
                testcase_result(1, table_1, 15, voltage15.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response16 As String = DMM.ReadLine()
                voltage16 = Double.Parse(response16.Trim())
                table_1.CurrentCell = table_1.Rows(16).Cells(0)                          'focus on fifth row
                testcase_result(1, table_1, 16, voltage16.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response17 As String = DMM.ReadLine()
                voltage17 = Double.Parse(response17.Trim())
                table_1.CurrentCell = table_1.Rows(17).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 17, voltage17.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response18 As String = DMM.ReadLine()
                voltage18 = Double.Parse(response18.Trim())
                table_1.CurrentCell = table_1.Rows(18).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 18, voltage18.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response19 As String = DMM.ReadLine()
                voltage19 = Double.Parse(response19.Trim())
                table_1.CurrentCell = table_1.Rows(19).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 19, voltage19.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response20 As String = DMM.ReadLine()
                voltage20 = Double.Parse(response20.Trim())
                table_1.CurrentCell = table_1.Rows(20).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 20, voltage20.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response21 As String = DMM.ReadLine()
                voltage21 = Double.Parse(response21.Trim())
                table_1.CurrentCell = table_1.Rows(21).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 21, voltage21.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response22 As String = DMM.ReadLine()
                voltage22 = Double.Parse(response22.Trim())
                table_1.CurrentCell = table_1.Rows(22).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 22, voltage22.ToString("F2") & "V")

                Thread.Sleep(delaySec * 1000)
                DMM.WriteLine("MEAS:VOLT?")
                Dim response23 As String = DMM.ReadLine()
                voltage23 = Double.Parse(response23.Trim())
                table_1.CurrentCell = table_1.Rows(23).Cells(0)                          'focus on sixth row
                testcase_result(1, table_1, 23, voltage23.ToString("F2") & "V")

                GroupBox3.Visible = True
                GroupBox4.Visible = True
                GroupBox5.Visible = True
                btn_report_save.Visible = True
                btn_wb.Visible = False
            End If
        Catch ex As Exception
            MessageBox.Show("Error during measurement: " & ex.Message)
        End Try
    End Sub



    '==============================Test Case Result Function=============================
    Public Sub testcase_result(dut As Byte, table As DataGridView, row_number As Byte, Optional observed_value As String = "")

        If observed_value <> "" Then
            table.Rows(row_number).Cells(5).Value = observed_value
        End If

        MyBase.Update()
        Application.DoEvents()

        '
        '
        Dim obs As Double = Double.Parse(
        table.Rows(row_number).Cells(5).Value.ToString().Replace("V", ""),
        Globalization.CultureInfo.InvariantCulture)
        'Dim obs As Double = Val(table.Rows(row_number).Cells(5).Value)
        Dim min As Double = Val(table.Rows(row_number).Cells(3).Value)
        Dim max As Double = Val(table.Rows(row_number).Cells(4).Value)

        If (obs < min) Or (obs > max) Then
            For i As Byte = 0 To 6
                table.Rows(row_number).Cells(i).Style.BackColor = Color.MistyRose
            Next
            table.Rows(row_number).Cells(6).Value = "FAIL"

        Else
            For i As Byte = 0 To 6
                table.Rows(row_number).Cells(i).Style.BackColor = Color.PaleGreen
            Next
            table.Rows(row_number).Cells(6).Value = "PASS"

        End If

        MyBase.Update()
        Application.DoEvents()

    End Sub
    Private Sub wait()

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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim Mes As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo)
        If Mes = DialogResult.Yes Then
            Application.Exit()
        Else
            Me.Show()
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btn_report_save.Click
        final_result()
        If TextBox1.Text <> "" AndAlso TextBox2.Text <> "" AndAlso TextBox3.Text <> "" AndAlso TextBox4.Text <> "" AndAlso txt_sim1.Text <> "" AndAlso txt_sim2.Text <> "" AndAlso txt_ethernat.Text <> "" Then
            export_to_excel()
        Else
            MessageBox.Show("All Data should fill prorperly")
        End If


    End Sub

    Private Sub export_to_excel()
        Dim excelApp As New Excel.Application
        Dim workbook As Excel.Workbook
        Dim worksheet As Excel.Worksheet
        'workbook = excelApp.Workbooks.Add()
        'worksheet = workbook.Sheets(1)

        '================ BASE FOLDER =================
        Dim baseFolder As String = "C:\Box_Assembly_Reports"
        If Not Directory.Exists(baseFolder) Then
            Directory.CreateDirectory(baseFolder)
        End If

        '================ DATE FOLDER =================
        Dim dateFolder As String = Path.Combine(
    baseFolder,
    DateTime.Today.ToString("yyyy-MM-dd")
)

        If Not Directory.Exists(dateFolder) Then
            Directory.CreateDirectory(dateFolder)
        End If

        '================ EXCEL FILE =================
        Dim filePath As String = Path.Combine(
    dateFolder,
    "Box_Assembly_Test_Reports.xlsx"
)

        If File.Exists(filePath) Then
            workbook = excelApp.Workbooks.Open(filePath)
        Else
            workbook = excelApp.Workbooks.Add()
        End If

        worksheet = workbook.Sheets(1)

        With worksheet
            .Range("A1:AJ1").Merge()
            .Cells(1, 1).Value = "TESTING REPORT ( BOX ASSEMBLY )"
            .Cells(1, 1).Font.Bold = True
            .Cells(1, 1).Font.Size = 16
            .Cells(1, 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        End With
        'worksheet.Range("AD1:AF1").Merge()
        'worksheet.Cells(1, 34).Value = "Shift : ____"
        'worksheet.Cells(1, 34).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight

        worksheet.Range("I2:T2").Merge()
        worksheet.Cells(2, 9).Value = "VOLTAGE TESTING WITHOUT BATTERY"
        worksheet.Cells(2, 9).Font.Bold = True
        worksheet.Cells(2, 9).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        worksheet.Range("U2:AF2").Merge()
        worksheet.Cells(2, 21).Value = "VOLTAGE TESTING WITH BATTERY"
        worksheet.Cells(2, 21).Font.Bold = True
        worksheet.Cells(2, 21).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        worksheet.Range("I3:N3").Merge()
        worksheet.Cells(3, 9).Value = "230V AC"
        worksheet.Cells(3, 9).Font.Bold = True
        worksheet.Cells(3, 9).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        worksheet.Range("O3:T3").Merge()
        worksheet.Cells(3, 15).Value = "440V AC"
        worksheet.Cells(3, 15).Font.Bold = True
        worksheet.Cells(3, 15).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        worksheet.Range("U3:Z3").Merge()
        worksheet.Cells(3, 21).Value = "230V AC"
        worksheet.Cells(3, 21).Font.Bold = True
        worksheet.Cells(3, 21).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        worksheet.Range("AA3:AF3").Merge()
        worksheet.Cells(3, 27).Value = "440V AC"
        worksheet.Cells(3, 27).Font.Bold = True
        worksheet.Cells(3, 27).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        worksheet.Range("AG2:AH2").Merge()
        worksheet.Cells(2, 33).Value = "Cellular test"
        worksheet.Cells(2, 33).Font.Bold = True
        worksheet.Cells(2, 33).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        worksheet.Cells(2, 35).Value = "Ethernet test"
        worksheet.Cells(2, 35).Font.Bold = True
        worksheet.Cells(2, 35).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        worksheet.Cells(2, 36).value = "Status"
        worksheet.Cells(2, 36).Font.Bold = True
        worksheet.Cells(2, 36).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

        'worksheet.Range("A2:A5").Merge()
        'worksheet.Cells(4, 1).Value = "Sr.No"
        'worksheet.Cells(4, 1).Font.Bold = True
        worksheet.Range("A2:A5").Merge()
        worksheet.Cells(2, 1).Value = "Sr.No"   ' ✅ TOP-LEFT cell
        worksheet.Cells(2, 1).Font.Bold = True
        worksheet.Cells(2, 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(2, 1).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

        worksheet.Range("B2:B5").Merge()
        worksheet.Cells(2, 2).Value = "Date"
        worksheet.Cells(2, 2).Font.Bold = True
        worksheet.Cells(2, 2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(2, 2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter


        worksheet.Range("C2:C5").Merge()
        worksheet.Cells(2, 3).Value = "Shift"
        worksheet.Cells(2, 3).Font.Bold = True
        worksheet.Cells(2, 3).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(2, 3).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter


        worksheet.Range("D2:D5").Merge()
        worksheet.Cells(2, 4).Value = "User Id_Name"
        worksheet.Cells(2, 4).Font.Bold = True
        worksheet.Cells(2, 4).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(2, 4).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter


        worksheet.Range("E2:E5").Merge()   ' ✅ FIXED
        worksheet.Cells(2, 5).Value = "PS Serial No"
        worksheet.Cells(2, 5).Font.Bold = True
        worksheet.Cells(2, 5).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(2, 5).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

        worksheet.Range("F2:F5").Merge()
        worksheet.Cells(2, 6).Value = "RF Serial No"
        worksheet.Cells(2, 6).Font.Bold = True
        worksheet.Cells(2, 6).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(2, 6).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

        worksheet.Range("G2:G5").Merge()
        worksheet.Cells(2, 7).Value = "EUI No."
        worksheet.Cells(2, 7).Font.Bold = True
        worksheet.Cells(2, 7).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(2, 7).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

        worksheet.Range("H2:H5").Merge()
        worksheet.Cells(2, 8).Value = "Production Pack Number"
        worksheet.Cells(2, 8).Font.Bold = True
        worksheet.Cells(2, 8).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(2, 8).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter


        '===================230V================
        worksheet.Range("I4:I5").Merge()
        worksheet.Cells(4, 9).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 9).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
        worksheet.Cells(4, 9).Value = "J2 (11-12.2V)"
        worksheet.Cells(4, 9).Font.Bold = True

        worksheet.Range("J4:J5").Merge()
        worksheet.Cells(4, 9).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 9).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
        worksheet.Cells(4, 10).Value = "J1G (408 - 5.2V)"
        worksheet.Cells(4, 10).Font.Bold = True

        worksheet.Range("K4:M4").Merge()
        worksheet.Cells(4, 11).Value = "J1E"
        worksheet.Cells(4, 11).Font.Bold = True
        worksheet.Cells(4, 11).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 11).HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter


        worksheet.Cells(5, 11).value = "TEMP. EVENT VOLT. (4.7-4.9V)"
        worksheet.Cells(5, 11).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 11).Font.Bold = True
        worksheet.Cells(5, 12).value = "BAT. EVENT VOLT. (0V)"
        worksheet.Cells(5, 12).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 12).Font.Bold = True
        worksheet.Cells(5, 13).value = "MAINS EVENT VOLT. (4.7-4.8V)"
        worksheet.Cells(5, 13).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 13).Font.Bold = True

        worksheet.Cells(4, 14).Value = "J1A"
        worksheet.Cells(4, 14).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 14).Font.Bold = True

        worksheet.Cells(5, 14).Value = "(1.8V-2.0V) With ther. assembly at room temp"
        worksheet.Cells(5, 14).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 14).Font.Bold = True
        '=========================440V========================
        worksheet.Range("O4:O5").Merge()
        worksheet.Cells(4, 15).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 15).HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter
        worksheet.Cells(4, 15).Value = "J2 (0V)"
        worksheet.Cells(4, 15).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 15).Font.Bold = True

        worksheet.Range("P4:P5").Merge()
        worksheet.Cells(4, 15).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 15).HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter
        worksheet.Cells(4, 16).Value = "J1G (0V)"
        worksheet.Cells(4, 16).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 16).Font.Bold = True

        worksheet.Range("Q4:S4").Merge()
        worksheet.Cells(4, 17).Value = "J1E"
        worksheet.Cells(4, 17).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 17).Font.Bold = True

        worksheet.Cells(4, 20).Value = "J1A"
        worksheet.Cells(4, 20).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 20).Font.Bold = True

        worksheet.Cells(5, 17).Value = "TEMP. EVENT VOLT. (0V)"
        worksheet.Cells(5, 17).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 17).Font.Bold = True

        worksheet.Cells(5, 18).Value = "BATT. EVENT VOLT. (0V)"
        worksheet.Cells(5, 18).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 18).Font.Bold = True

        worksheet.Cells(5, 19).Value = "MAINS EVENT VOLT.(0V)"
        worksheet.Cells(5, 19).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 19).Font.Bold = True

        worksheet.Cells(5, 20).Value = "(0V) With thermister assembly at room temp"
        worksheet.Cells(5, 20).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 20).Font.Bold = True

        '=====================230V===============================
        worksheet.Range("U4:U5").Merge()
        worksheet.Cells(4, 21).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 21).HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter
        worksheet.Cells(4, 21).Value = "J2 (11V -12.2V)"
        worksheet.Cells(4, 21).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 21).Font.Bold = True


        worksheet.Range("V4:V5").Merge()
        worksheet.Cells(4, 22).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 22).HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter
        worksheet.Cells(4, 22).Value = "J1G (4.8-5.2)"
        worksheet.Cells(4, 22).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 22).Font.Bold = True

        worksheet.Range("W4:Y4").Merge()
        worksheet.Cells(4, 23).Value = "J1E"
        worksheet.Cells(4, 23).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 23).Font.Bold = True

        worksheet.Cells(5, 23).Value = "TEMP. EVENT VOLT. (4.7-4.9V)"
        worksheet.Cells(5, 23).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 23).Font.Bold = True

        worksheet.Cells(5, 24).Value = "BAT. EVENT VOLT. (4.7-4.9V)"
        worksheet.Cells(5, 24).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 24).Font.Bold = True

        worksheet.Cells(5, 25).Value = "MAINS EVENT VOLT. (4.7-4.9V)"
        worksheet.Cells(5, 25).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 25).Font.Bold = True

        worksheet.Cells(4, 26).Value = "J1A"
        worksheet.Cells(4, 26).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 26).Font.Bold = True

        worksheet.Cells(5, 26).Value = "(1.8V-2.0V) With thermister assembly at room temp"
        worksheet.Cells(5, 26).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 26).Font.Bold = True
        '===========440v=====================

        worksheet.Range("AA4:AA5").Merge()
        worksheet.Cells(4, 27).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 27).HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter
        worksheet.Cells(4, 27).Value = "J2 (11V -12.2V)"
        worksheet.Cells(4, 27).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 27).Font.Bold = True


        worksheet.Range("AB4:AB5").Merge()
        worksheet.Cells(4, 28).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 28).HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter
        worksheet.Cells(4, 28).Value = "J1G (4.8-5.2)"
        worksheet.Cells(4, 28).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 28).Font.Bold = True

        worksheet.Range("AC4:AE4").Merge()
        worksheet.Cells(4, 29).Value = "J1E"
        worksheet.Cells(4, 29).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 29).Font.Bold = True

        worksheet.Cells(4, 32).Value = "J1A"
        worksheet.Cells(4, 32).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(4, 32).Font.Bold = True

        worksheet.Cells(5, 29).Value = "TEMP. EVENT VOLT. (4.7-4.9V)"
        worksheet.Cells(5, 29).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 29).Font.Bold = True

        worksheet.Cells(5, 30).Value = "BAT. EVENT VOLT. (4.7-4.9V)"
        worksheet.Cells(5, 30).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 30).Font.Bold = True

        worksheet.Cells(5, 31).Value = "MAINS EVENT VOLT. (0V)"
        worksheet.Cells(5, 31).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 31).Font.Bold = True

        worksheet.Cells(5, 32).Value = "(1.8V-2.0V) With thermister assembly at room temp"
        worksheet.Cells(5, 32).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 32).Font.Bold = True

        worksheet.Range("AG3:AG5").Merge()

        worksheet.Cells(3, 33).Value = "100% on SIM1"
        worksheet.Cells(3, 33).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(5, 33).Font.Bold = True

        worksheet.Range("AH3:AH5").Merge()
        worksheet.Cells(3, 34).Value = "100% on SIM2"
        worksheet.Cells(3, 34).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(3, 34).Font.Bold = True

        worksheet.Range("AI3:AI5").Merge()
        worksheet.Cells(3, 35).Value = "100% of daily production"
        worksheet.Cells(3, 35).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(3, 35).Font.Bold = True

        worksheet.Range("AJ3:AJ5").Merge()
        worksheet.Cells(3, 36).Value = "Pass or Fail"
        worksheet.Cells(3, 36).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        worksheet.Cells(3, 36).Font.Bold = True





        '================ FIND NEXT EMPTY ROW =================
        Dim lastRow As Integer = worksheet.Cells(worksheet.Rows.Count, 1).End(Excel.XlDirection.xlUp).Row
        Dim dataRow As Integer

        If lastRow < 6 Then
            dataRow = 6
        Else
            dataRow = lastRow + 1
        End If

        worksheet.Cells(dataRow, 1).Value = dataRow - 5                        ' Sr.No
        worksheet.Cells(dataRow, 2).Value = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")
        worksheet.Cells(dataRow, 3).Value = GetShiftByTime()                       ' Shift
        worksheet.Cells(dataRow, 4).Value = lbl_user_id.Text & "_" & lbl_user_name.Text                           ' User Id_Name
        worksheet.Cells(dataRow, 5).Value = TextBox1.Text                                    ' PS Serial No
        worksheet.Cells(dataRow, 6).Value = TextBox2.Text               ' RF Serial No
        worksheet.Cells(dataRow, 7).Value = TextBox3.Text               ' EUI No
        worksheet.Cells(dataRow, 8).Value = TextBox4.Text               ' Production Pack No

        worksheet.Cells(dataRow, 9).Value = voltage.ToString("F2") & "V"        ' J2 (11-12.2V)
        worksheet.Cells(dataRow, 10).Value = voltage1.ToString("F2") & "V"      ' J1G (408 - 5.2V)
        worksheet.Cells(dataRow, 11).Value = voltage2.ToString("F2") & "V"      ' J1E - TEMPERATURE EVENT VOLTAGE (4.7-4.9V)
        worksheet.Cells(dataRow, 12).Value = voltage3.ToString("F2") & "V"      ' J1E - BATTERY EVENT VOLTAGE (0V)
        worksheet.Cells(dataRow, 13).Value = voltage4.ToString("F2") & "V"      ' J1E - MAINS EVENT VOLTAGE (4.7-4.8V)")
        worksheet.Cells(dataRow, 14).Value = voltage5.ToString("F2") & "V"      ' J1A (1.8V-2.0V) With thermister assembly at room temp

        worksheet.Cells(dataRow, 15).Value = voltage6.ToString("F2") & "V"      ' J2 (0V)
        worksheet.Cells(dataRow, 16).Value = voltage7.ToString("F2") & "V"      ' J1G (0V)
        worksheet.Cells(dataRow, 17).Value = voltage8.ToString("F2") & "V"      ' J1E - TEMPERATURE EVENT VOLTAGE (0V)
        worksheet.Cells(dataRow, 18).Value = voltage9.ToString("F2") & "V"      ' J1E - BATTERY EVENT VOLTAGE (0V)
        worksheet.Cells(dataRow, 19).Value = voltage10.ToString("F2") & "V"    ' J1E - MAINS EVENT VOLTAGE(0V)
        worksheet.Cells(dataRow, 20).Value = voltage11.ToString("F2") & "V"    ' J1A (0V) With thermister assembly at room temp

        worksheet.Cells(dataRow, 21).Value = voltage12.ToString("F2") & "V"    ' J2 (11V -12.2V)
        worksheet.Cells(dataRow, 22).Value = voltage13.ToString("F2") & "V"    ' J1G (4.8-5.2)
        worksheet.Cells(dataRow, 23).Value = voltage14.ToString("F2") & "V"    ' J1E - TEMPERATURE EVENT VOLTAGE (4.7-4.9V)
        worksheet.Cells(dataRow, 24).Value = voltage15.ToString("F2") & "V"    ' J1E - BATTERY EVENT VOLTAGE (4.7-4.9V)
        worksheet.Cells(dataRow, 25).Value = voltage16.ToString("F2") & "V"    ' J1E - MAINS EVENT VOLTAGE (4.7-4.9V")
        worksheet.Cells(dataRow, 26).Value = voltage17.ToString("F2") & "V"    ' J1A (1.8V-2.0V) With thermister assembly at room temp

        worksheet.Cells(dataRow, 27).Value = voltage18.ToString("F2") & "V"    ' J2 (11V -12.2V)
        worksheet.Cells(dataRow, 28).Value = voltage19.ToString("F2") & "V"    ' J1G (4.8-5.2)
        worksheet.Cells(dataRow, 29).Value = voltage20.ToString("F2") & "V"    ' J1E - TEMPERATURE EVENT VOLTAGE (4.7-4.9V)
        worksheet.Cells(dataRow, 30).Value = voltage21.ToString("F2") & "V"    ' J1E - BATTERY EVENT VOLTAGE (4.7-4.9V)
        worksheet.Cells(dataRow, 31).Value = voltage22.ToString("F2") & "V"    ' J1E - MAINS EVENT VOLTAGE (0V)
        worksheet.Cells(dataRow, 32).Value = voltage23.ToString("F2") & "V"    ' J1A (1.8V-2.0V) With thermister assembly at room temp

        worksheet.Cells(dataRow, 33).Value = txt_sim1.Text             ' SIM1
        worksheet.Cells(dataRow, 34).Value = txt_sim2.Text           ' SIM2
        worksheet.Cells(dataRow, 35).Value = txt_ethernat.Text       ' Ethernet
        worksheet.Cells(dataRow, 36).Value = lbl_status.Text          ' Final Status
        'dataRow = lastUsedRow + 1
        Dim dataRange1 As Excel.Range =
    worksheet.Range("A" & dataRow & ":AJ" & dataRow)

        With dataRange1
            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            .WrapText = True
        End With


        Dim headerRange As Excel.Range = worksheet.Range("A1:AJ5")

        With headerRange
            ' Inside borders
            .Borders(Excel.XlBordersIndex.xlInsideHorizontal).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlInsideHorizontal).Weight = Excel.XlBorderWeight.xlThin

            .Borders(Excel.XlBordersIndex.xlInsideVertical).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlInsideVertical).Weight = Excel.XlBorderWeight.xlThin

            ' Outside borders
            .Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeLeft).Weight = Excel.XlBorderWeight.xlMedium

            .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeRight).Weight = Excel.XlBorderWeight.xlMedium

            .Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeTop).Weight = Excel.XlBorderWeight.xlMedium

            .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeBottom).Weight = Excel.XlBorderWeight.xlMedium
        End With

        Dim dataRange As Excel.Range = worksheet.Range("A" & dataRow & ":AJ" & dataRow)
        With dataRange
            ' Inside borders
            .Borders(Excel.XlBordersIndex.xlInsideHorizontal).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlInsideHorizontal).Weight = Excel.XlBorderWeight.xlThin

            .Borders(Excel.XlBordersIndex.xlInsideVertical).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlInsideVertical).Weight = Excel.XlBorderWeight.xlThin

            ' Outside borders
            .Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeLeft).Weight = Excel.XlBorderWeight.xlThin

            .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeRight).Weight = Excel.XlBorderWeight.xlThin

            .Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeTop).Weight = Excel.XlBorderWeight.xlThin

            .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeBottom).Weight = Excel.XlBorderWeight.xlThin
        End With

        With dataRange
            .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
        End With
        dataRange.WrapText = True
        dataRange.EntireRow.AutoFit()
        excelApp.DisplayAlerts = False
        workbook.SaveAs(filePath)
        excelApp.Quit()
        workbook.Close(True)

        Marshal.ReleaseComObject(worksheet)
        Marshal.ReleaseComObject(workbook)
        Marshal.ReleaseComObject(excelApp)

        worksheet = Nothing
        workbook = Nothing
        excelApp = Nothing

        GC.Collect()
        GC.WaitForPendingFinalizers()

        next_board()
    End Sub

    Private Sub ReleaseObject(ByVal obj As Object)
        Try
            Marshal.ReleaseComObject(obj)
        Catch
        Finally

            obj = Nothing
            GC.Collect()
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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btn_wb.Click

        test_case_with_battery()
        btn_report_save.Select()
    End Sub

    Private Sub next_board()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        txt_sim1.Text = ""
        txt_sim2.Text = ""
        txt_ethernat.Text = ""
        lbl_status.Text = ""
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        RadioButton3.Checked = False
        RadioButton4.Checked = False
        RadioButton5.Checked = False
        RadioButton6.Checked = False
        btn_report_save.Visible = False
        btn_wob.Visible = True
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False

        table_1.Rows.Clear()
        setup_gridview()
        setup_testcase()
        TextBox1.Select()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        ComboBox1.Enabled = True
    End Sub
End Class