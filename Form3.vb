Imports System.Configuration
Imports System.Globalization
Imports System.IO
Imports System.IO.Ports
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button
Public Class Form3
    Dim relay As New SerialPort
    Dim DMM As New SerialPort
    Private ReadOnly dmmLock As New Object
    Private ReadOnly relayLock As New Object
    Private isTestingRunning As Boolean = False
    Dim passed_tests As Byte = 0
    Dim failed_tests As Byte = 0
    Dim total_tests As Byte = 0
    ' Dim delaySec As Integer
    Dim Shift As String
    Private totalCycleTime As Double = 0

    Private isAbortRequested As Boolean = False
    Private isTestRunning As Boolean = False
    Private currentPSU As String = ""
    Private currentRF As String = ""
    Private currentEUI As String = ""
    Private currentPP As String = ""
    Private closingApp As Boolean = False
    Private Sub ConnectDevices()

        Try
            Dim dmmPort As String = ConfigurationManager.AppSettings("DMM_Port")
            Dim dmmBaud As Integer = Convert.ToInt32(ConfigurationManager.AppSettings("DMM_Baud"))

            Dim relayPort As String = ConfigurationManager.AppSettings("Relay_Port")
            Dim relayBaud As Integer = Convert.ToInt32(ConfigurationManager.AppSettings("Relay_Baud"))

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

            'Relay
            With relay
                If .IsOpen Then .Close()
                .PortName = relayPort
                .BaudRate = relayBaud
                .DataBits = 8
                .Parity = Parity.None
                .StopBits = StopBits.One
                .Handshake = Handshake.None
                .Encoding = System.Text.Encoding.Default
                .ReadTimeout = 20000
                .Open()
            End With

            wait(1000)
            relay.DiscardInBuffer()
            relay.DiscardOutBuffer()



        Catch ex As Exception
            MessageBox.Show("Device connection failed : " & ex.Message)
            Application.Exit()
        End Try

    End Sub
    'Private appMutex As Mutex
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        ConnectDevices()
        If Not relay.IsOpen Or Not DMM.IsOpen Then
            MessageBox.Show("Devices not connected.")
            Return
        End If
        ALL_RELAYERS_OFF()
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

        DMM.WriteLine("*RST")
        Thread.Sleep(100)

        DMM.WriteLine("CONF:VOLT:DC")
        Thread.Sleep(100)
        DMM.WriteLine("RANGE 4")
        Thread.Sleep(100)
        DMM.WriteLine("RATE M")
        Thread.Sleep(100)
        GroupBox3.Visible = False
        Button4.Enabled = False
        Button5.Enabled = False

    End Sub


    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown

        'If e.KeyCode = Keys.Enter Then
        '    TextBox1.Enabled = False
        '    If TextBox1.Text.Length <> 11 Then
        '        MessageBox.Show("Invalid PSU Serial Number Length")
        '        TextBox1.Focus()
        '        Exit Sub
        '    End If
        '    If TextBox1.Text.Trim() = "" Then
        '        MessageBox.Show("Field cannot be empty", "Validation",
        '                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        e.SuppressKeyPress = True
        '        TextBox1.Focus()
        '    Else

        '        TextBox2.Focus()
        '        e.SuppressKeyPress = True
        '    End If
        'End If

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True   ' Enter sound avoid

            Dim srNo As String = TextBox1.Text.Trim().ToUpper()

            ' 1️⃣ Empty Check
            If srNo = "" Then
                MessageBox.Show("Field cannot be empty", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TextBox1.Focus()
                Exit Sub
            End If

            ' 2️⃣ Length Check
            If srNo.Length <> 11 Then
                MessageBox.Show("Invalid PSU Serial Number Length")
                TextBox1.Focus()
                Exit Sub
            End If
            'Dim pattern As String = "^D[0-9]{4}[A-Z][0-9]{5}$"
            Dim year As String = "yy"
            Dim data As String = DateTime.Now.ToString(year)
            Dim current_year As Integer = Convert.ToInt32(data)

            ' Format Check
            Dim pattern As String = "^D" & current_year.ToString("00") & "[A-Z][0-9]{5}$"

            If Not Regex.IsMatch(srNo, pattern) Then
                MessageBox.Show("Invalid PSU Serial Number Format")
                TextBox1.Focus()
                Exit Sub
            End If


            TextBox1.Text = srNo
            TextBox1.Enabled = False
            TextBox2.Focus()

        End If

    End Sub

    Private Sub TextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox2.KeyDown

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

        'If e.KeyCode = Keys.Enter Then
        '    If TextBox3.Text.Length <> 11 Then
        '        MessageBox.Show("EUI must be in format XX-XX-XX-XX")
        '        TextBox3.Focus()
        '        Exit Sub
        '    End If
        '    If TextBox3.Text.Trim() = "" Then
        '        MessageBox.Show("Field cannot be empty", "Validation",
        '                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        e.SuppressKeyPress = True
        '        TextBox3.Focus()
        '    Else
        '        TextBox3.Enabled = False
        '        e.SuppressKeyPress = True
        '        TextBox4.Focus()
        '    End If
        'End If

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            ' remove hidden scanner characters
            Dim eui As String = TextBox3.Text.Trim().
                            Replace(vbCr, "").
                            Replace(vbLf, "")
            TextBox3.Text = eui

            ' empty check
            If eui = "" Then
                MessageBox.Show("Field cannot be empty", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TextBox3.Focus()
                Exit Sub
            End If

            ' strict QR validation
            Dim pattern As String = "^[0-9A-Fa-f]{2}-[0-9A-Fa-f]{2}-[0-9A-Fa-f]{2}-[0-9A-Fa-f]{2}$"
            ' Dim pattern As String = "^[0-9A-Fa-f]{2}-[0-9A-Fa-f]{2}-[0-9A-Fa-f]{2}-[0-9A-Fa-f]{2}$"
            If Not System.Text.RegularExpressions.Regex.IsMatch(eui, pattern) Then
                MessageBox.Show("Wrong QR. Scan the correct EUI label.",
                            "EUI Format Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                TextBox3.SelectAll()
                TextBox3.Focus()
                Exit Sub
            End If

            TextBox3.Enabled = False
            TextBox4.Focus()
        End If
    End Sub

    Private Sub TextBox4_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox4.KeyDown

        If e.KeyCode = Keys.Enter Then
            TextBox4.Enabled = False
            If TextBox4.Text.Trim() = "" Then
                MessageBox.Show("Field cannot be empty", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                e.SuppressKeyPress = True
                TextBox4.Focus()
            ElseIf TextBox4.Text <> "" Then
                Button1.Focus()
            Else
                e.SuppressKeyPress = True
            End If
        End If
    End Sub

    Private Sub setup_gridview()
        table_1.Rows.Add(36)
        For i As Integer = 0 To 35
            table_1.Rows(i).Cells(0).Value = (i + 1).ToString()
        Next
    End Sub
    Private Sub setup_testcase()


        table_1.Rows(0).Cells(2).Value = "DC O/P With AC Mains@TP32/33 VS GND.(4.5-5.5)"
        table_1.Rows(1).Cells(2).Value = "DC O/P with AC Mains@TP3/34 VS GND.(VRF_OUT)_(4.5-5.5)"
        table_1.Rows(2).Cells(2).Value = "DC O/P with AC Mains@TP4/5 VS GND. (VIN_STAT)_(4.5-5.5)"
        table_1.Rows(3).Cells(2).Value = "DC O/P with AC Mains@TP6/7 VS GND. (BATT_STAT)TOGGLE UPTO 0V-5V"
        table_1.Rows(3).Cells(2).Style.Font = New Font("Times New Roman", 7, FontStyle.Bold)
        table_1.Rows(4).Cells(2).Value = "DC O/P with AC Mains@TP11/12 VS GND. (TEMP_STAT)_(0-0.2)"
        table_1.Rows(5).Cells(2).Value = "DC O/P with AC Mains@TP9/8 VS GND. (TSRAW)_(4.05-4.95)"
        table_1.Rows(6).Cells(2).Value = "DC O/P with AC Mains@TP23/24 VS GND. (BAT+)_(0-0.2)"
        table_1.Rows(7).Cells(2).Value = "DC O/P with AC Mains@TP15/16 VS GND. (NTC1)_(3.78-4.62)"

        table_1.Rows(0).Cells(3).Value = "4.5"
        table_1.Rows(1).Cells(3).Value = "4.5"
        table_1.Rows(2).Cells(3).Value = "4.5"
        table_1.Rows(3).Cells(3).Value = "0"
        table_1.Rows(4).Cells(3).Value = "0"
        table_1.Rows(5).Cells(3).Value = "4.05"
        table_1.Rows(6).Cells(3).Value = "0"
        table_1.Rows(7).Cells(3).Value = "3.78"

        table_1.Rows(0).Cells(4).Value = "5.5"
        table_1.Rows(1).Cells(4).Value = "5.5"
        table_1.Rows(2).Cells(4).Value = "5.5"
        table_1.Rows(3).Cells(4).Value = "5.0"
        table_1.Rows(4).Cells(4).Value = "0.2"
        table_1.Rows(5).Cells(4).Value = "4.95"
        table_1.Rows(6).Cells(4).Value = "0.2"
        table_1.Rows(7).Cells(4).Value = "4.62"

        Dim headerFont As New Font("Times New Roman", 7, FontStyle.Bold)

        table_1.Rows(8).Cells(1).Value = "TESTCASE"
        table_1.Rows(8).Cells(1).Style.Font = headerFont
        table_1.Rows(8).Cells(1).Style.BackColor = Color.DarkOrange

        table_1.Rows(8).Cells(2).Value = "TEST WITH THERMISTER CONNECTED"
        table_1.Rows(8).Cells(2).Style.Font = headerFont
        table_1.Rows(8).Cells(2).Style.BackColor = Color.DarkOrange

        table_1.Rows(8).Cells(3).Value = "MIN LIMIT"
        table_1.Rows(8).Cells(3).Style.Font = headerFont
        table_1.Rows(8).Cells(3).Style.BackColor = Color.DarkOrange

        table_1.Rows(8).Cells(4).Value = "MAX LIMIT"
        table_1.Rows(8).Cells(4).Style.Font = headerFont
        table_1.Rows(8).Cells(4).Style.BackColor = Color.DarkOrange

        table_1.Rows(8).Cells(5).Value = "OBSERVED VALUE"
        table_1.Rows(8).Cells(5).Style.Font = headerFont
        table_1.Rows(8).Cells(5).Style.BackColor = Color.DarkOrange

        table_1.Rows(8).Cells(6).Value = "STATUS"
        table_1.Rows(8).Cells(6).Style.Font = headerFont
        table_1.Rows(8).Cells(6).Style.BackColor = Color.DarkOrange

        table_1.Rows(9).Cells(2).Value = "DC O/P With AC Mains@TP32/33 VS GND.(4.5-5.5)"
        table_1.Rows(10).Cells(2).Value = "DC O/P with AC Mains@TP3/34 VS GND.(VRF_OUT)_(4.5-8.4)"
        table_1.Rows(11).Cells(2).Value = "DC O/P with AC Mains@TP4/5 VS GND. (VIN_STAT)_(4.5-5.5)"
        table_1.Rows(12).Cells(2).Value = "DC O/P with AC Mains@TP6/7 VS GND. (BATT_STAT)_(0-0.2)"
        table_1.Rows(13).Cells(2).Value = "DC O/P with AC Mains@TP11/12 VS GND. (TEMP_STAT)_(0-0.2)"
        table_1.Rows(14).Cells(2).Value = "DC O/P with AC Mains@TP9/8 VS GND. (TSRAW)_(2.7_3.3)"
        table_1.Rows(15).Cells(2).Value = "DC O/P with AC Mains@TP23/24 VS GND. (BAT+)_(7.47-9.13)"
        table_1.Rows(16).Cells(2).Value = "DC O/P with AC Mains@TP15/16 VS GND. (NTC1)_(2.8-3.63)"

        table_1.Rows(9).Cells(3).Value = "4.5"
        table_1.Rows(10).Cells(3).Value = "4.5"
        table_1.Rows(11).Cells(3).Value = "4.5"
        table_1.Rows(12).Cells(3).Value = "0"
        table_1.Rows(13).Cells(3).Value = "0"
        table_1.Rows(14).Cells(3).Value = "2.7"
        table_1.Rows(15).Cells(3).Value = "7.47"
        table_1.Rows(16).Cells(3).Value = "2.8"

        table_1.Rows(9).Cells(4).Value = "5.5"
        table_1.Rows(10).Cells(4).Value = "8.4"
        table_1.Rows(11).Cells(4).Value = "5.5"
        table_1.Rows(12).Cells(4).Value = "0.2"
        table_1.Rows(13).Cells(4).Value = "0.2"
        table_1.Rows(14).Cells(4).Value = "3.3"
        table_1.Rows(15).Cells(4).Value = "9.13"
        table_1.Rows(16).Cells(4).Value = "3.63"



        table_1.Rows(17).Cells(1).Value = "TESTCASE"
        table_1.Rows(17).Cells(1).Style.Font = headerFont
        table_1.Rows(17).Cells(1).Style.BackColor = Color.DarkOrange

        table_1.Rows(17).Cells(2).Value = "TEST WITH THERMISTER CONNECTED AND BATTERY CONNECTED"
        table_1.Rows(17).Cells(2).Style.Font = headerFont
        table_1.Rows(17).Cells(2).Style.BackColor = Color.DarkOrange

        table_1.Rows(17).Cells(3).Value = "MIN LIMIT"
        table_1.Rows(17).Cells(3).Style.Font = headerFont
        table_1.Rows(17).Cells(3).Style.BackColor = Color.DarkOrange

        table_1.Rows(17).Cells(4).Value = "MAX LIMIT"
        table_1.Rows(17).Cells(4).Style.Font = headerFont
        table_1.Rows(17).Cells(4).Style.BackColor = Color.DarkOrange

        table_1.Rows(17).Cells(5).Value = "OBSERVED VALUE"
        table_1.Rows(17).Cells(5).Style.Font = headerFont
        table_1.Rows(17).Cells(5).Style.BackColor = Color.DarkOrange

        table_1.Rows(17).Cells(6).Value = "STATUS"
        table_1.Rows(17).Cells(6).Style.Font = headerFont
        table_1.Rows(17).Cells(6).Style.BackColor = Color.DarkOrange

        table_1.Rows(18).Cells(2).Value = "DC O/P With AC Mains@TP32/33 VS GND.(4.5-5.5)"
        table_1.Rows(19).Cells(2).Value = "DC O/P with AC Mains@TP3/34 VS GND.(VRF_OUT)_(5.0-8.4)"
        table_1.Rows(20).Cells(2).Value = "DC O/P with AC Mains@TP4/5 VS GND. (VIN_STAT)_(4.5-5.5)"
        table_1.Rows(21).Cells(2).Value = "DC O/P with AC Mains@TP6/7 VS GND. (BATT_STAT)_(0-0.2)"
        table_1.Rows(22).Cells(2).Value = "DC O/P with AC Mains@TP11/12 VS GND. (TEMP_STAT)_(0-0.2)"
        table_1.Rows(23).Cells(2).Value = "DC O/P with AC Mains@TP9/8 VS GND. (TSRAW)_(2.7-3.3)"
        table_1.Rows(24).Cells(2).Value = "DC O/P with AC Mains@TP23/24 VS GND. (BAT+)_(5.0-8.4)"
        table_1.Rows(25).Cells(2).Value = "DC O/P with AC Mains@TP15/16 VS GND. (NTC1)_(2.9-3.63)"

        table_1.Rows(18).Cells(3).Value = "4.5"
        table_1.Rows(19).Cells(3).Value = "5.0"
        table_1.Rows(20).Cells(3).Value = "4.5"
        table_1.Rows(21).Cells(3).Value = "0"
        table_1.Rows(22).Cells(3).Value = "0"
        table_1.Rows(23).Cells(3).Value = "2.7"
        table_1.Rows(24).Cells(3).Value = "5.0"
        table_1.Rows(25).Cells(3).Value = "2.8"

        table_1.Rows(18).Cells(4).Value = "5.5"
        table_1.Rows(19).Cells(4).Value = "8.4"
        table_1.Rows(20).Cells(4).Value = "5.5"
        table_1.Rows(21).Cells(4).Value = "0.2"
        table_1.Rows(22).Cells(4).Value = "0.2"
        table_1.Rows(23).Cells(4).Value = "3.3"
        table_1.Rows(24).Cells(4).Value = "8.4"
        table_1.Rows(25).Cells(4).Value = "3.63"

        table_1.Rows(26).Cells(1).Value = "TESTCASE"
        table_1.Rows(26).Cells(1).Style.Font = headerFont
        table_1.Rows(26).Cells(1).Style.BackColor = Color.DarkOrange

        table_1.Rows(26).Cells(2).Value = "TEST WITH THERMISTER CONNECTED AND BATT CONNECTED MAINS OFF"
        table_1.Rows(26).Cells(2).Style.Font = headerFont
        table_1.Rows(26).Cells(2).Style.BackColor = Color.DarkOrange

        table_1.Rows(26).Cells(3).Value = "MIN LIMIT"
        table_1.Rows(26).Cells(3).Style.Font = headerFont
        table_1.Rows(26).Cells(3).Style.BackColor = Color.DarkOrange

        table_1.Rows(26).Cells(4).Value = "MAX LIMIT"
        table_1.Rows(26).Cells(4).Style.Font = headerFont
        table_1.Rows(26).Cells(4).Style.BackColor = Color.DarkOrange

        table_1.Rows(26).Cells(5).Value = "OBSERVED VALUE"
        table_1.Rows(26).Cells(5).Style.Font = headerFont
        table_1.Rows(26).Cells(5).Style.BackColor = Color.DarkOrange

        table_1.Rows(26).Cells(6).Value = "STATUS"
        table_1.Rows(26).Cells(6).Style.Font = headerFont
        table_1.Rows(26).Cells(6).Style.BackColor = Color.DarkOrange

        table_1.Rows(27).Cells(2).Value = "DC O/P With AC Mains OFF@TP32/33 VS GND.(0-3.0)"
        table_1.Rows(28).Cells(2).Value = "DC O/P with AC Mains OFF@TP3/34 VS GND.(VRF_OUT)_(5.0-8.4)"
        table_1.Rows(29).Cells(2).Value = "DC O/P with AC Mains OFF@TP4/5 VS GND. (VIN_STAT)_(0-0.2)"
        table_1.Rows(30).Cells(2).Value = "DC O/P with AC Mains OFF@TP6/7 VS GND. (BATT_STAT)_(4.5-5.5)"
        table_1.Rows(31).Cells(2).Value = "DC O/P with AC Mains OFF@TP11/12 VS GND. (TEMP_STAT)_(0-0.2)"
        table_1.Rows(32).Cells(2).Value = "DC O/P with AC Mains OFF@TP9/8 VS GND. (TSRAW)_(0-4.95)"
        table_1.Rows(33).Cells(2).Value = "DC O/P with AC Mains OFF@TP23/24 VS GND. (BAT+)_(5.0-8.4)"
        table_1.Rows(34).Cells(2).Value = "DC O/P with AC Mains OFF@TP15/16 VS GND. (NTC1)_(0-0.2)"

        table_1.Rows(27).Cells(3).Value = "0"
        table_1.Rows(28).Cells(3).Value = "5.0"
        table_1.Rows(29).Cells(3).Value = "0"
        table_1.Rows(30).Cells(3).Value = "4.5"
        table_1.Rows(31).Cells(3).Value = "0"
        table_1.Rows(32).Cells(3).Value = "0"
        table_1.Rows(33).Cells(3).Value = "5.0"
        table_1.Rows(34).Cells(3).Value = "0"

        table_1.Rows(27).Cells(4).Value = "3.0"
        table_1.Rows(28).Cells(4).Value = "8.4"
        table_1.Rows(29).Cells(4).Value = "0.2"
        table_1.Rows(30).Cells(4).Value = "5.5"
        table_1.Rows(31).Cells(4).Value = "0.2"
        table_1.Rows(32).Cells(4).Value = "4.95"
        table_1.Rows(33).Cells(4).Value = "8.4"
        table_1.Rows(34).Cells(4).Value = "0.2"

        table_1.Rows(35).Cells(2).Value = "SIM TEST"
        table_1.Rows(35).Cells(3).Value = "-"
        table_1.Rows(35).Cells(4).Value = "-"
    End Sub

    Private Sub SafeUI(action As Action)
        If Me.InvokeRequired Then
            Me.Invoke(action)
        Else
            action()
        End If
    End Sub



    Public Sub testcase_result(dut As Byte, table As DataGridView, row_number As Byte, Optional observed_value As String = "")

        ''Write observed value
        'If observed_value <> "" Then
        '    table.Rows(row_number).Cells(5).Value = observed_value
        'ElseIf observed_value = "-0" Then
        '    table.Rows(row_number).Cells(5).Value = "0"
        'End If
        Dim value As Double



        If Double.TryParse(observed_value, value) Then

            If value <= 0 Then
                table.Rows(row_number).Cells(5).Value = "0"
            Else
                table.Rows(row_number).Cells(5).Value = Math.Round(value, 2).ToString("F2")
            End If

        Else
            table.Rows(row_number).Cells(5).Value = "0"
        End If

        Dim obs As Double
        Dim min As Double
        Dim max As Double

        '================ OBSERVED VALUE =================
        If Not Double.TryParse(Convert.ToString(table.Rows(row_number).Cells(5).Value),
                           Globalization.NumberStyles.Any,
                           Globalization.CultureInfo.InvariantCulture, obs) Then

            table.Rows(row_number).Cells(6).Value = "ERROR"
            For i As Integer = 0 To 6
                table.Rows(row_number).Cells(i).Style.BackColor = Color.LightYellow
            Next
            Exit Sub
        End If

        '================ MIN VALUE =================
        If Not Double.TryParse(Convert.ToString(table.Rows(row_number).Cells(3).Value),
                           Globalization.NumberStyles.Any,
                           Globalization.CultureInfo.InvariantCulture, min) Then

            table.Rows(row_number).Cells(6).Value = "LIMIT ERR"
            Exit Sub
        End If

        '================ MAX VALUE =================
        If Not Double.TryParse(Convert.ToString(table.Rows(row_number).Cells(4).Value),
                           Globalization.NumberStyles.Any,
                           Globalization.CultureInfo.InvariantCulture, max) Then

            table.Rows(row_number).Cells(6).Value = "LIMIT ERR"
            Exit Sub
        End If

        '================ COMPARISON =================
        If obs < min OrElse obs > max Then
            For i As Integer = 0 To 6
                table.Rows(row_number).Cells(i).Style.BackColor = Color.MistyRose
            Next
            table.Rows(row_number).Cells(6).Value = "FAIL"
        Else
            For i As Integer = 0 To 6
                table.Rows(row_number).Cells(i).Style.BackColor = Color.PaleGreen
            Next
            table.Rows(row_number).Cells(6).Value = "PASS"
        End If

    End Sub
    Public Sub numato_write(ByVal request_string As String, ByVal delay_time_in_ms As Integer)
        If Not relay.IsOpen Then
            relay.Open()
        End If
        relay.DiscardInBuffer()
        relay.Write(request_string & vbCr)
        wait(delay_time_in_ms)
        relay.ReadExisting()
    End Sub

    Private Sub ScrollToRow(rowIndex As Integer)

        If table_1.InvokeRequired Then
            table_1.Invoke(New Action(Of Integer)(AddressOf ScrollToRow), rowIndex)
            Return
        End If

        If rowIndex < 0 OrElse rowIndex >= table_1.Rows.Count Then Exit Sub

        ' Row select karo
        table_1.ClearSelection()
        table_1.Rows(rowIndex).Selected = True

        ' Ek row upar se show karna (if possible)
        Dim displayIndex As Integer = Math.Max(rowIndex - 5, 0)

        table_1.FirstDisplayedScrollingRowIndex = displayIndex

    End Sub
    Private Function TEST_WITH_MAINS_ON() As Boolean

        If Not relay.IsOpen Or Not DMM.IsOpen Then
            MessageBox.Show("Devices not connected")
            Return False
        End If

        If MessageBox.Show("Please connect AC Mains and click OK to continue.",
                       "AC Mains Connection",
                       MessageBoxButtons.OKCancel,
                       MessageBoxIcon.Information) <> DialogResult.OK Then
            MessageBox.Show("Test aborted by user.")
            Return False
        End If

        Try
            '=====TP32/33==================
            ' Turn ON mains
            If CheckAbort() Then Return False
            numato_write("relay on 0 ", 50)

            ' VERY IMPORTANT
            wait(1500)   ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage

            DMM.DiscardInBuffer()
            DMM.DiscardOutBuffer()
            wait(100)
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200) ' small delay for response
            ' Read response
            Dim response As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage As Double
            If Double.TryParse(response, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage) Then
                ScrollToRow(0)
                testcase_result(1, table_1, 0, voltage.ToString("F2", CultureInfo.InvariantCulture))
            Else
                ScrollToRow(0)
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 0 ", 50)
            If CheckAbort() Then Return False
            '===============TP3/34============
            wait(500) ' allow relay stabilize


            numato_write("relay on 1 ", 50)
            wait(1500)   ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response1 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage1 As Double
            If Double.TryParse(response1, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage1) Then
                ScrollToRow(1)
                testcase_result(1, table_1, 1, voltage1.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 1 ", 50)
            If CheckAbort() Then Return False
            '==================TP4/5===================

            wait(300) ' allow relay stabilize
            numato_write("relay on 2 ", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response2 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage2 As Double
            If Double.TryParse(response2, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage2) Then
                ScrollToRow(2)
                testcase_result(1, table_1, 2, voltage2.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 2 ", 50)
            If CheckAbort() Then Return False
            '==================TP6/7===================
            wait(300) ' allow relay stabilize
            numato_write("relay on 3", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response3 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage3 As Double
            If Double.TryParse(response3, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage3) Then
                ScrollToRow(3)
                testcase_result(1, table_1, 3, voltage3.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 3", 50)
            If CheckAbort() Then Return False
            '==================TP11/12===================

            wait(300) ' allow relay stabilize
            numato_write("relay on 4", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response4 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage4 As Double
            If Double.TryParse(response4, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage4) Then
                ScrollToRow(4)
                testcase_result(1, table_1, 4, voltage4.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 4", 50)
            If CheckAbort() Then Return False
            '==================TP9/8===================
            wait(300) ' allow relay stabilize
            numato_write("relay on 5", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response5 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage5 As Double
            If Double.TryParse(response5, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage5) Then
                ScrollToRow(5)
                testcase_result(1, table_1, 5, voltage5.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 5", 50)
            If CheckAbort() Then Return False
            '==================TP23/24===================
            wait(300) ' allow relay stabilize
            numato_write("relay on 6", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response6 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage6 As Double
            If Double.TryParse(response6, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage6) Then
                ScrollToRow(6)
                testcase_result(1, table_1, 6, voltage6.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 6", 50)
            '==================TP15/16===================
            wait(300) ' allow relay stabilize
            numato_write("relay on 7", 50)
            If CheckAbort() Then Return False
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response7 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage7 As Double
            If Double.TryParse(response7, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage7) Then
                ScrollToRow(7)
                testcase_result(1, table_1, 7, voltage7.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 7", 50)
            If CheckAbort() Then Return False
        Catch ex As Exception
            MessageBox.Show("Error during test execution: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            SafeShutdown()
            Return False
        End Try
        Return True

    End Function

    Private Function TEST_WITH_THERMISTER_CONNECTED() As Boolean

        Dim dialogResult As DialogResult = MessageBox.Show("Please connect thermistor and click OK to continue.",
                       "Thermistor Connection",
                       MessageBoxButtons.OKCancel,
                       MessageBoxIcon.Information)
        If dialogResult <> DialogResult.OK Then
            MessageBox.Show("Test aborted by user.")
            Return False

        End If
        Try
            '=====TP32/33==================
            ' Turn ON mains
            If CheckAbort() Then Return False
            Thermistor_ON()
            numato_write("relay on 0 ", 50)

            ' VERY IMPORTANT
            wait(1500)   ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage As Double
            If Double.TryParse(response, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage) Then
                ScrollToRow(9)
                testcase_result(1, table_1, 9, voltage.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 0 ", 50)
            If CheckAbort() Then Return False
            '===============TP3/34============
            wait(200) ' allow relay stabilize


            numato_write("relay on 1 ", 50)
            wait(1500)   ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response1 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage1 As Double
            If Double.TryParse(response1, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage1) Then
                ScrollToRow(10)
                testcase_result(1, table_1, 10, voltage1.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 1 ", 50)
            If CheckAbort() Then Return False
            '==================TP4/5===================

            wait(200) ' allow relay stabilize
            numato_write("relay on 2 ", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response2 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage2 As Double
            If Double.TryParse(response2, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage2) Then
                ScrollToRow(11)
                testcase_result(1, table_1, 11, voltage2.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 2 ", 50)
            If CheckAbort() Then Return False
            '==================TP6/7===================
            wait(200) ' allow relay stabilize
            numato_write("relay on 3", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response3 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage3 As Double
            If Double.TryParse(response3, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage3) Then
                ScrollToRow(12)
                testcase_result(1, table_1, 12, voltage3.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 3", 50)
            If CheckAbort() Then Return False
            '==================TP11/12===================

            wait(200) ' allow relay stabilize
            numato_write("relay on 4", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response4 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage4 As Double
            If Double.TryParse(response4, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage4) Then
                ScrollToRow(13)
                testcase_result(1, table_1, 13, voltage4.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 4", 50)
            If CheckAbort() Then Return False
            '==================TP9/8===================
            wait(200) ' allow relay stabilize
            numato_write("relay on 5", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response5 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage5 As Double
            If Double.TryParse(response5, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage5) Then
                ScrollToRow(14)
                testcase_result(1, table_1, 14, voltage5.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 5", 50)
            If CheckAbort() Then Return False
            '==================TP23/24===================
            wait(200) ' allow relay stabilize
            numato_write("relay on 6", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response6 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage6 As Double
            If Double.TryParse(response6, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage6) Then
                ScrollToRow(15)
                testcase_result(1, table_1, 15, voltage6.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 6", 50)
            '==================TP15/16===================
            wait(200) ' allow relay stabilize
            numato_write("relay on 7", 50)
            If CheckAbort() Then Return False
            wait(1500) ' allow relay + AC stabilize
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response7 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage7 As Double
            If Double.TryParse(response7, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage7) Then
                ScrollToRow(16)
                testcase_result(1, table_1, 16, voltage7.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 7", 50)
            Thermistor_OFF()
        Catch ex As Exception
            MessageBox.Show("Error during test execution: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Attempt to turn off all relays to leave system in safe state
            SafeShutdown()

            Return False
        End Try

        Return True
    End Function
    Private Function TEST_WITH_THERMISTER_AND_BATTERY_CONNECTED() As Boolean


        Dim dialogResult As DialogResult = MessageBox.Show("Please connect thermistor  and battery then click OK to continue.",
                       "Thermistor Connection",
                       MessageBoxButtons.OKCancel,
                       MessageBoxIcon.Information)
        If dialogResult <> DialogResult.OK Then
            MessageBox.Show("Test aborted by user.")
            Return False

        End If
        Try
            '=====TP32/33==================
            ' Turn ON mains
            If CheckAbort() Then Return False
            Thermistor_ON()
            wait(100)
            Battery_ON()
            numato_write("relay on 0 ", 50)



            ' VERY IMPORTANT
            wait(1500)   ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage As Double
            If Double.TryParse(response, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage) Then
                ScrollToRow(18)
                testcase_result(1, table_1, 18, voltage.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 0 ", 50)
            If CheckAbort() Then Return False
            '===============TP3/34============
            wait(200) ' allow relay stabilize


            numato_write("relay on 1 ", 50)
            wait(1500)   ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response1 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage1 As Double
            If Double.TryParse(response1, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage1) Then
                ScrollToRow(19)
                testcase_result(1, table_1, 19, voltage1.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 1 ", 50)
            If CheckAbort() Then Return False
            '==================TP4/5===================

            wait(200) ' allow relay stabilize
            numato_write("relay on 2 ", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response2 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage2 As Double
            If Double.TryParse(response2, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage2) Then
                ScrollToRow(20)
                testcase_result(1, table_1, 20, voltage2.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 2 ", 50)
            If CheckAbort() Then Return False
            '==================TP6/7===================
            wait(200) ' allow relay stabilize
            numato_write("relay on 3", 50)
            wait(1500) ' allow relay + AC stabilize
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response3 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage3 As Double
            If Double.TryParse(response3, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage3) Then
                ScrollToRow(21)
                testcase_result(1, table_1, 21, voltage3.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 3", 50)

            '==================TP11/12===================

            wait(200) ' allow relay stabilize
            numato_write("relay on 4", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response4 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage4 As Double
            If Double.TryParse(response4, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage4) Then
                ScrollToRow(22)
                testcase_result(1, table_1, 22, voltage4.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 4", 50)

            '==================TP9/8===================
            wait(200) ' allow relay stabilize
            numato_write("relay on 5", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response5 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage5 As Double
            If Double.TryParse(response5, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage5) Then
                ScrollToRow(23)
                testcase_result(1, table_1, 23, voltage5.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 5", 50)
            If CheckAbort() Then Return False
            '==================TP23/24===================
            wait(200) ' allow relay stabilize
            numato_write("relay on 6", 50)
            wait(1500) ' allow relay + AC stabilize
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response6 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage6 As Double
            If Double.TryParse(response6, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage6) Then
                ScrollToRow(24)
                testcase_result(1, table_1, 24, voltage6.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 6", 50)
            '==================TP15/16===================
            wait(200) ' allow relay stabilize
            numato_write("relay on 7", 50)

            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response7 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage7 As Double
            If Double.TryParse(response7, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage7) Then
                ScrollToRow(25)
                testcase_result(1, table_1, 25, voltage7.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 7", 50)
            If CheckAbort() Then Return False
            Thermistor_OFF()
            wait(100)
            Battery_OFF()
        Catch ex As Exception
            MessageBox.Show("Error during test execution: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Attempt to turn off all relays to leave system in safe state
            SafeShutdown()
            Return False
        End Try

        Return True
    End Function
    Private Function TEST_WITH_MAINS_OFF() As Boolean


        Dim dialogResult As DialogResult = MessageBox.Show("Please Switch Off Mains AC click OK to continue.",
                       "Thermistor Connection",
                       MessageBoxButtons.OKCancel,
                       MessageBoxIcon.Information)
        If dialogResult <> DialogResult.OK Then
            MessageBox.Show("Test aborted by user.")
            Return False

        End If
        Try
            '=====TP32/33==================
            ' Turn ON mains
            If CheckAbort() Then Return False
            Thermistor_ON()
            wait(100)
            Battery_ON()
            numato_write("relay on 0 ", 50)

            ' VERY IMPORTANT
            wait(1500)   ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage As Double
            If Double.TryParse(response, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage) Then
                ScrollToRow(27)
                testcase_result(1, table_1, 27, voltage.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 0 ", 50)
            If CheckAbort() Then Return False
            '===============TP3/34============
            wait(500) ' allow relay stabilize


            numato_write("relay on 1 ", 50)
            wait(1500)   ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response1 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage1 As Double
            If Double.TryParse(response1, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage1) Then
                ScrollToRow(28)
                testcase_result(1, table_1, 28, voltage1.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 1 ", 50)
            If CheckAbort() Then Return False

            '==================TP4/5===================

            wait(500) ' allow relay stabilize
            numato_write("relay on 2 ", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()

            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response2 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage2 As Double
            If Double.TryParse(response2, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage2) Then
                ScrollToRow(29)
                testcase_result(1, table_1, 29, voltage2.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 2 ", 50)
            If CheckAbort() Then Return False
            '==================TP6/7===================
            wait(500) ' allow relay stabilize
            numato_write("relay on 3", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response3 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage3 As Double
            If Double.TryParse(response3, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage3) Then
                ScrollToRow(30)
                testcase_result(1, table_1, 30, voltage3.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 3", 50)
            If CheckAbort() Then Return False
            '==================TP11/12===================

            wait(500) ' allow relay stabilize
            numato_write("relay on 4", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response4 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage4 As Double
            If Double.TryParse(response4, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage4) Then
                ScrollToRow(31)
                testcase_result(1, table_1, 31, voltage4.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            numato_write("relay off 4", 50)
            If CheckAbort() Then Return False
            '==================TP9/8===================
            wait(500) ' allow relay stabilize
            numato_write("relay on 5", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response5 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage5 As Double
            If Double.TryParse(response5, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage5) Then
                ScrollToRow(32)
                testcase_result(1, table_1, 32, voltage5.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 5", 50)
            If CheckAbort() Then Return False
            '==================TP23/24===================
            wait(500) ' allow relay stabilize
            numato_write("relay on 6", 50)
            wait(1500) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response6 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage6 As Double
            If Double.TryParse(response6, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage6) Then
                ScrollToRow(33)
                testcase_result(1, table_1, 33, voltage6.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 6", 50)
            If CheckAbort() Then Return False
            '==================TP15/16===================
            wait(500) ' allow relay stabilize
            numato_write("relay on 7", 50)

            wait(2000) ' allow relay + AC stabilize
            If CheckAbort() Then Return False
            ' Clear old garbage
            DMM.DiscardInBuffer()
            ' Ask measurement
            DMM.WriteLine("MEAS:VOLT?")
            wait(200)
            ' Read response
            Dim response7 As String = DMM.ReadLine().Trim()
            ' Parse to double
            Dim voltage7 As Double
            If Double.TryParse(response7, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, voltage7) Then
                ScrollToRow(34)
                testcase_result(1, table_1, 34, voltage7.ToString("F2", CultureInfo.InvariantCulture))
            Else
                MessageBox.Show("Failed to parse voltage measurement.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            numato_write("relay off 7", 50)
            If CheckAbort() Then Return False
            Thermistor_OFF()
            wait(100)
            Battery_OFF()
        Catch ex As Exception
            MessageBox.Show("Error during test execution: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Attempt to turn off all relays to leave system in safe state
            SafeShutdown()
            Return False
        End Try
        Return True
    End Function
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

    Private Sub RadioButton6_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton6.CheckedChanged
        If Not RadioButton6.Checked Then Exit Sub
        If RadioButton6.Checked Then
            txt_sim1.Text = "PASS"
            table_1.CurrentCell = table_1.Rows(35).Cells(0)
            table_1.Rows(35).Cells(5).Value = "OK"
            table_1.Rows(35).Cells(6).Value = "PASS"
            'table_1.Rows(24).Cells(6).Style.BackColor = Color.PaleGreen
            For Each cell As DataGridViewCell In table_1.Rows(35).Cells
                cell.Style.BackColor = Color.PaleGreen
            Next
            ExportCSVReport()
            ONLY_TEXTBOX_CLEAR()
        Else
            txt_sim1.Text = ""
            table_1.Rows(35).Cells(6).Value = ""
            table_1.Rows(35).Cells(5).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(35).Cells
                cell.Style.BackColor = Color.White
            Next
        End If


    End Sub

    Private Sub RadioButton5_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton5.CheckedChanged
        If Not RadioButton5.Checked Then Exit Sub
        If RadioButton5.Checked Then
            txt_sim1.Text = "FAIL"
            table_1.CurrentCell = table_1.Rows(35).Cells(0)
            table_1.Rows(35).Cells(5).Value = "NOT OK"
            table_1.Rows(35).Cells(6).Value = "FAIL"
            For Each cell As DataGridViewCell In table_1.Rows(35).Cells
                cell.Style.BackColor = Color.IndianRed
            Next
            ExportCSVReport()
            ONLY_TEXTBOX_CLEAR()
        Else
            txt_sim1.Text = ""
            table_1.Rows(35).Cells(5).Value = ""
            table_1.Rows(35).Cells(6).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(35).Cells
                cell.Style.BackColor = Color.White
            Next
        End If


    End Sub
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged

        If RadioButton1.Checked Then
            txt_sim1.Text = "SKIP"
            table_1.CurrentCell = table_1.Rows(35).Cells(0)
            table_1.Rows(35).Cells(5).Value = "SKIP"
            table_1.Rows(35).Cells(6).Value = "SKIP"
            For Each cell As DataGridViewCell In table_1.Rows(35).Cells
                cell.Style.BackColor = Color.IndianRed
            Next
            ExportCSVReport()
            ONLY_TEXTBOX_CLEAR()
        Else
            txt_sim1.Text = ""
            table_1.Rows(35).Cells(5).Value = ""
            table_1.Rows(35).Cells(6).Value = ""
            For Each cell As DataGridViewCell In table_1.Rows(35).Cells
                cell.Style.BackColor = Color.White
            Next
        End If


    End Sub

    Private Sub Thermistor_ON()
        numato_write("relay on 8", 100)
        numato_write("relay on 9", 100)

        Threading.Thread.Sleep(300)
    End Sub

    Private Sub Thermistor_OFF()
        numato_write("relay off 8", 100)
        numato_write("relay off 9", 100)
    End Sub
    Private Sub Battery_ON()
        numato_write("relay on A", 100)
        numato_write("relay on B", 100)
        Threading.Thread.Sleep(500) 'battery stabilize
    End Sub

    Private Sub Battery_OFF()
        numato_write("relay off A", 100)
        numato_write("relay off B", 100)
    End Sub

    Private Sub ALL_RELAYERS_OFF()
        For i As Integer = 0 To 9
            Try
                numato_write("relay off " & i.ToString(), 50)
            Catch ex2 As Exception
            End Try
        Next
        Thermistor_OFF()
        Battery_OFF()
    End Sub
    'Private Sub ExportCSVReport()

    '    Try
    '        Dim folder As String = "D:\Box GW 3-Phase\"
    '        Dim filePath As String = folder & "GW 3-Phase Report.csv"

    '        ' create folder if not exists
    '        If Not Directory.Exists(folder) Then
    '            Directory.CreateDirectory(folder)
    '        End If

    '        Dim fileExists As Boolean = File.Exists(filePath)

    '        Using sw As New StreamWriter(filePath, True)

    '            ' ---------------- HEADER ----------------
    '            If Not fileExists Then

    '                sw.Write("DateTime,Shift,Operator,PSU Serial No.,RF Serial No.,EUI No.,Production Pack No.,")

    '                ' All TP Names (32 columns)
    '                For i As Integer = 0 To 34

    '                    If Not IsTestRow(i) Then Continue For

    '                    Dim tpName As String = ""

    '                    If table_1.Rows(i).Cells(2).Value IsNot Nothing Then
    '                        tpName = table_1.Rows(i).Cells(2).Value.ToString().Replace(",", " ")
    '                    End If

    '                    sw.Write(tpName & ",")

    '                Next

    '                sw.WriteLine("FinalResult")

    '            End If


    '            ' ---------------- DATA ----------------
    '            Dim shiftName As String = GetShiftByTime()

    '            Dim operatorName As String = lbl_user_id.Text & " _ " & lbl_user_name.Text
    '            Dim psu As String = TextBox1.Text
    '            Dim rf As String = TextBox2.Text
    '            Dim eui As String = TextBox3.Text
    '            Dim pp As String = TextBox4.Text
    '            Dim finalResultText As String = lbl_status.Text

    '            ' basic info
    '            sw.Write(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") & ",")
    '            sw.Write(shiftName & ",")
    '            sw.Write(operatorName & ",")
    '            sw.Write(psu & ",")
    '            sw.Write(rf & ",")
    '            sw.Write(eui & ",")
    '            sw.Write(pp & ",")

    '            ' 32 readings
    '            For i As Integer = 0 To 34

    '                If Not IsTestRow(i) Then Continue For

    '                Dim val As String = ""

    '                If table_1.Rows(i).Cells(5).Value IsNot Nothing Then
    '                    val = table_1.Rows(i).Cells(5).Value.ToString().Replace("V", "").Trim()
    '                End If

    '                sw.Write(val & ",")

    '            Next

    '            sw.WriteLine(finalResultText)

    '        End Using



    '    Catch ex As IOException
    '        MessageBox.Show("Please close Excel file (GW 3-Phase Report.csv) and press START again.")

    '    Catch ex As Exception
    '        MessageBox.Show("CSV Export Error : " & ex.Message)
    '    End Try
    '    wait(100)
    '    ONLY_TEXTBOX_CLEAR()

    'End Sub

    Private Sub ExportCSVReport()

        Try
            Dim folder As String = "D:\Box GW 3-Phase\"
            Dim filePath As String = folder & "GW 3-Phase Report.csv"

            ' Create folder if not exists
            If Not Directory.Exists(folder) Then
                Directory.CreateDirectory(folder)
            End If

            Dim header As String = ""
            Dim oldData As String = ""
            Dim nextSrNo As Integer = 1

            ' ==============================
            ' IF FILE EXISTS
            ' ==============================
            If File.Exists(filePath) Then

                Dim allLines() As String = File.ReadAllLines(filePath)

                If allLines.Length > 0 Then
                    header = allLines(0)
                End If

                If allLines.Length > 1 Then
                    oldData = String.Join(Environment.NewLine, allLines.Skip(1))

                    ' SAFE SR NO (Row Count Based)
                    nextSrNo = allLines.Length
                End If

            Else
                ' ==============================
                ' CREATE HEADER FIRST TIME
                ' ==============================

                Dim sbHeader As New StringBuilder()

                sbHeader.Append("SR NO,DateTime,Shift,Operator,PSU Serial No.,RF Serial No.,EUI No.,Production Pack No.,OverallStatus,")

                For i As Integer = 0 To 34
                    If Not IsTestRow(i) Then Continue For

                    Dim tpName As String = ""

                    If table_1.Rows(i).Cells(2).Value IsNot Nothing Then
                        tpName = table_1.Rows(i).Cells(2).Value.ToString().Replace(",", " ")
                    End If

                    sbHeader.Append(tpName & ",")
                Next

                sbHeader.Append("SIM TEST")

                header = sbHeader.ToString()
            End If


            ' ==============================
            ' CREATE NEW RECORD
            ' ==============================
            Dim newLine As New StringBuilder()

            newLine.Append(nextSrNo.ToString() & ",")
            newLine.Append(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") & ",")
            newLine.Append(GetShiftByTime() & ",")
            newLine.Append(lbl_user_id.Text & " _ " & lbl_user_name.Text & ",")
            newLine.Append(currentPSU & ",")
            newLine.Append(currentRF & ",")
            newLine.Append(currentEUI & ",")
            newLine.Append(currentPP & ",")
            newLine.Append(lbl_status.Text & ",")

            For i As Integer = 0 To 34
                If Not IsTestRow(i) Then Continue For

                Dim val As String = ""

                If table_1.Rows(i).Cells(5).Value IsNot Nothing Then
                    val = table_1.Rows(i).Cells(5).Value.ToString().Replace("V", "").Trim()
                End If

                newLine.Append(val & ",")
            Next

            newLine.AppendLine(txt_sim1.Text)


            ' ==============================
            ' REWRITE FILE (Latest on Top)
            ' ==============================
            Using sw As New StreamWriter(filePath, False)

                sw.WriteLine(header)              ' Header
                sw.Write(newLine.ToString())      ' Latest Record

                If oldData <> "" Then
                    sw.WriteLine(oldData)         ' Previous Records
                End If

            End Using

        Catch ex As IOException
            MessageBox.Show("Please close Excel file and press START again.")

        Catch ex As Exception
            MessageBox.Show("CSV Export Error : " & ex.Message)

        End Try

    End Sub

    'Private Sub ExportCSVReport()

    '    Try
    '        Dim folder As String = "D:\Box GW 3-Phase\"
    '        Dim filePath As String = folder & "GW 3-Phase Report.csv"

    '        If Not Directory.Exists(folder) Then
    '            Directory.CreateDirectory(folder)
    '        End If

    '        Dim header As String = ""
    '        Dim oldData As String = ""

    '        ' -------- If file exists --------
    '        If File.Exists(filePath) Then

    '            Dim allLines() As String = File.ReadAllLines(filePath)

    '            If allLines.Length > 0 Then
    '                header = allLines(0)
    '            End If

    '            If allLines.Length > 1 Then
    '                oldData = String.Join(Environment.NewLine, allLines.Skip(1))
    '            End If

    '        Else
    '            ' -------- If file NOT exists → Create Header --------

    '            Dim sbHeader As New System.Text.StringBuilder()

    '            sbHeader.Append("DateTime,Shift,Operator,PSU Serial No.,RF Serial No.,EUI No.,Production Pack No.,OverallStatus,")

    '            For i As Integer = 0 To 34

    '                If Not IsTestRow(i) Then Continue For

    '                Dim tpName As String = ""

    '                If table_1.Rows(i).Cells(2).Value IsNot Nothing Then
    '                    tpName = table_1.Rows(i).Cells(2).Value.ToString().Replace(",", " ")
    '                End If

    '                sbHeader.Append(tpName & ",")

    '            Next

    '            sbHeader.Append("SIM TEST")
    '            header = sbHeader.ToString() '

    '        End If


    '        ' -------- Prepare New Record --------
    '        Dim newLine As New System.Text.StringBuilder()

    '        newLine.Append(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") & ",")
    '        newLine.Append(GetShiftByTime() & ",")
    '        newLine.Append(lbl_user_id.Text & " _ " & lbl_user_name.Text & ",")
    '        newLine.Append(currentPSU & ",")
    '        newLine.Append(currentRF & ",")
    '        newLine.Append(currentEUI & ",")
    '        newLine.Append(currentPP & ",")
    '        newLine.Append(lbl_status.Text & ",")

    '        For i As Integer = 0 To 34

    '            If Not IsTestRow(i) Then Continue For

    '            Dim val As String = ""

    '            If table_1.Rows(i).Cells(5).Value IsNot Nothing Then
    '                val = table_1.Rows(i).Cells(5).Value.ToString().Replace("V", "").Trim()
    '            End If

    '            newLine.Append(val & ",")

    '        Next

    '        newLine.AppendLine(txt_sim1.Text)


    '        ' -------- Rewrite File --------
    '        Using sw As New StreamWriter(filePath, False)

    '            sw.WriteLine(header)           ' Header
    '            sw.Write(newLine.ToString())   ' Latest record

    '            If oldData <> "" Then
    '                sw.WriteLine(oldData)      ' Old records
    '            End If

    '        End Using


    '    Catch ex As IOException
    '        MessageBox.Show("Please close Excel file and press START again.")

    '    Catch ex As Exception
    '        MessageBox.Show("CSV Export Error : " & ex.Message)
    '    End Try

    'End Sub


    Private Function IsTestRow(rowIndex As Integer) As Boolean
        If rowIndex = 8 Or rowIndex = 17 Or rowIndex = 26 Then
            Return False
        End If
        Return True
    End Function



    'Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
    '    Dim Mes As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
    '    If Mes = DialogResult.No Then Exit Sub
    '    ALL_RELAYERS_OFF()
    '    relay.Close()
    '    DMM.Close()
    '    Application.Exit()
    'End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        If MessageBox.Show("Are you sure you want to exit?", "Exit",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Return

        closingApp = True
        isAbortRequested = True
        isTestRunning = False

        SafeShutdown()

        Try
            If DMM IsNot Nothing AndAlso DMM.IsOpen Then
                DMM.ReadTimeout = 100
                DMM.DiscardInBuffer()
                DMM.DiscardOutBuffer()
                DMM.Close()
            End If
        Catch
            MessageBox.Show("Unable to Close DMM Port Please check Hardware")
        End Try

        Try
            If relay IsNot Nothing AndAlso relay.IsOpen Then
                relay.Close()
            End If
        Catch
            MessageBox.Show("")
        End Try

        Environment.Exit(0)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If String.IsNullOrWhiteSpace(TextBox1.Text) OrElse String.IsNullOrWhiteSpace(TextBox2.Text) OrElse String.IsNullOrWhiteSpace(TextBox3.Text) OrElse String.IsNullOrWhiteSpace(TextBox4.Text) Then
            MessageBox.Show("please Scan All Serial Number Properly")
            TextBox1.Enabled = True
            TextBox2.Enabled = True
            TextBox3.Enabled = True
            TextBox1.Clear()
            TextBox2.Clear()
            TextBox3.Clear()
            TextBox1.Select()
            Exit Sub
        End If
        currentPSU = TextBox1.Text.Trim()
        currentRF = TextBox2.Text.Trim()
        currentEUI = TextBox3.Text.Trim()
        currentPP = TextBox4.Text.Trim()
        If isTestRunning Then Exit Sub

        isAbortRequested = False
        isTestRunning = True

        Button1.Enabled = False
        ' Button3.Enabled = True

        next_board()

        Dim startTime As DateTime = DateTime.Now

        Try

            '    Dim result As Boolean = RunFullTest()

            '    If result Then
            '        GroupBox3.Visible = True
            '        LIMIT_COMPARISON()

            '        MessageBox.Show("Test Completed Successfully")
            '    Else
            '        MessageBox.Show("Test Aborted")
            '    End If
            Try

                Dim testCompleted As Boolean = RunFullTest()

                If Not testCompleted Then
                    MessageBox.Show("Test Aborted")
                    Exit Sub
                End If



                LIMIT_COMPARISON()

                If lbl_status.Text = "PASS" Then

                    MessageBox.Show("Test Completed - PASS")
                    GroupBox3.Visible = True
                    Button5.Enabled = True
                    'Button4.Enabled = True
                Else
                    MessageBox.Show("Test Completed - FAIL")
                    GroupBox3.Visible = True
                    Button5.Enabled = True
                    'Button4.Enabled = True
                End If

            Catch ex As Exception
                MessageBox.Show("Unexpected Error: " & ex.Message)
            End Try


        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            SafeShutdown()   ' Always run
            Dim endTime As DateTime = DateTime.Now
            Dim duration As TimeSpan = endTime - startTime
            Label5.Text = duration.TotalSeconds.ToString("F2") & " sec"

            isTestRunning = False
            Button1.Enabled = True
            ' Button3.Enabled = False
            TextBox1.Enabled = True
            TextBox2.Enabled = True
            TextBox3.Enabled = True
            TextBox1.Clear()
            TextBox2.Clear()
            TextBox3.Clear()
            TextBox1.Select()
        End Try
    End Sub


    Private Function RunFullTest() As Boolean

        If Not TEST_WITH_MAINS_ON() Then Return False
        If CheckAbort() Then Return False

        If Not TEST_WITH_THERMISTER_CONNECTED() Then Return False
        If CheckAbort() Then Return False

        If Not TEST_WITH_THERMISTER_AND_BATTERY_CONNECTED() Then Return False
        If CheckAbort() Then Return False

        If Not TEST_WITH_MAINS_OFF() Then Return False
        If CheckAbort() Then Return False
        Return True
    End Function

    Private Sub next_board()

        ' Reset table values
        For i As Integer = 0 To table_1.Rows.Count - 1

            If Not IsTestRow(i) Then Continue For

            table_1.Rows(i).Cells(5).Value = Nothing
            table_1.Rows(i).Cells(6).Value = Nothing

            ' Reset cell colors
            For c As Integer = 0 To 6
                table_1.Rows(i).Cells(c).Style.BackColor = Color.White
            Next

        Next

        Label5.Text = "0"
        lbl_status.Text = ""
        lbl_status.BackColor = SystemColors.Control
    End Sub
    Private Sub ONLY_TEXTBOX_CLEAR()
        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        Button1.Enabled = True

        ' Clear operator input
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()

        ' Focus for next scan
        TextBox1.Select()
        txt_sim1.Text = ""
        RadioButton6.Checked = False
        RadioButton5.Checked = False
        RadioButton1.Checked = False
        GroupBox3.Visible = False

    End Sub

    Private Sub LIMIT_COMPARISON()

        Try

            Dim required_Rows As Integer() = {0, 1, 2, 3, 4, 5, 6, 7,
                                         9, 10, 11, 12, 13, 14, 15, 16,
                                         18, 19, 20, 21, 22, 23, 24, 25,
                                         27, 28, 29, 30, 31, 32, 33, 34}

            For Each rowIndex As Integer In required_Rows

                Dim cellObj = table_1.Rows(rowIndex).Cells(6).Value

                ' If Empty → Stop
                If cellObj Is Nothing OrElse String.IsNullOrWhiteSpace(cellObj.ToString()) Then
                    lbl_status.Text = "FAIL"
                    lbl_status.BackColor = Color.Red

                    MessageBox.Show("Row " & rowIndex & " not completed.",
                                "Test Incomplete",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)

                    Exit Sub
                End If

                Dim status As String = cellObj.ToString().Trim()

                ' If Not PASS → Stop
                If status <> "PASS" Then
                    lbl_status.Text = "FAIL"
                    lbl_status.BackColor = Color.IndianRed

                    failed_tests += 1
                    lbl_fail.Text = failed_tests.ToString()
                    lbl_total.Text = (passed_tests + failed_tests).ToString()

                    Exit Sub
                End If

            Next

            '  If All PASS
            lbl_status.Text = "PASS"
            lbl_status.BackColor = Color.LimeGreen

            passed_tests += 1
            lbl_pass.Text = passed_tests.ToString()
            lbl_total.Text = (passed_tests + failed_tests).ToString()

        Catch ex As Exception
            lbl_status.Text = "FAIL"
            lbl_status.BackColor = Color.Red
        End Try

    End Sub
    ' Private appClosing As Boolean = False
    Private Sub Form3_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        closingApp = True
        isAbortRequested = True
    End Sub
    Private Function CheckAbort() As Boolean
        If isAbortRequested Then
            SafeShutdown()
            Return True
        End If
        Return False
    End Function

    Private Sub waitWithAbortCheck(milliseconds As Integer)
        Dim sw As New Stopwatch()
        sw.Start()

        While sw.ElapsedMilliseconds < milliseconds
            Application.DoEvents()

            If isAbortRequested Then Exit While

            Threading.Thread.Sleep(20)
        End While
        sw.Stop()

    End Sub
    Private Sub wait(x As Integer)
        Dim wait_start As DateTime = DateTime.Now
        While (DateTime.Now - wait_start).TotalMilliseconds < x
            Application.DoEvents()
            MyBase.Update()
        End While
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If isTestRunning Then
            isAbortRequested = True
        End If
    End Sub
    Private Sub SafeShutdown()
        For i As Integer = 0 To 7
            Try
                numato_write("relay off " & i.ToString(), 50)
            Catch
            End Try
        Next

        Thermistor_OFF()
        Battery_OFF()
    End Sub


    Private Sub txt_sim1_TextChanged(sender As Object, e As EventArgs) Handles txt_sim1.TextChanged

        Dim status As String = txt_sim1.Text.Trim().ToUpper()

        ' Reset all radio buttons first
        'RadioButton6.Checked = False
        'RadioButton5.Checked = False
        'RadioButton1.Checked = False

        Select Case status
            Case "PASS"
                'RadioButton6.Checked = True
                txt_sim1.BackColor = Color.LimeGreen

            Case "FAIL"
                'RadioButton5.Checked = True
                txt_sim1.BackColor = Color.IndianRed

            Case "SKIP"
                ' RadioButton1.Checked = True
                txt_sim1.BackColor = Color.LightYellow

            Case Else
                txt_sim1.BackColor = Color.White
        End Select

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        TextBox4.Enabled = True
    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click
        Form4.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Button5.Enabled = False
        Button4.Enabled = True
        Battery_ON()
        wait(100)
        Thermistor_ON()
        MessageBox.Show("Battery and Thermister Relay Is on Please After SIM Come Online Switch Off Relay.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Button4.Enabled = False
        Battery_OFF()
        wait(100)
        Thermistor_OFF()
        MessageBox.Show("Battery and Thermister Relay Is off.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


End Class