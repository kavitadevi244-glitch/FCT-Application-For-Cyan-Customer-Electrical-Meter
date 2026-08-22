Imports System.Data.SqlClient

Public Class Form1
    Public Shared User_id As String
    Public Shared user_name As String
    Dim conn_str As String = "Data Source=192.168.5.7;Initial Catalog=SFCS;User ID=sa;Password=STPLadmin098;TrustServerCertificate=True"
    Dim cnn As New SqlConnection(conn_str)
    Dim cmd As SqlCommand
    Dim sdr As SqlDataReader
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim same_app() As Process
        same_app = Process.GetProcessesByName("GW7_Box_Final_Test")
        If same_app.Count > 1 Then
            MsgBox("Application Is already open !!!", MsgBoxStyle.Critical, "Attention")
            Application.Exit()
            Exit Sub
        End If
        txtbox_emp_id.Clear()
        txtbox_password.Clear()
        txtbox_emp_id.Select()

        Try
            Dim query As String = "SELECT * FROM app_ver WHERE App_ID = @App_ID"

            Using cnn As New SqlConnection(conn_str)
                Using cmd As New SqlCommand(query, cnn)
                    cmd.Parameters.AddWithValue("@App_ID", Form3.Label11.Text)
                    cnn.Open()
                    Using sdr As SqlDataReader = cmd.ExecuteReader()
                        If sdr.Read() Then
                            If sdr("Ver").ToString() <> Form3.Label12.Text Then
                                MsgBox("You are not running latest application., आप नवीनतम एप्लिकेशन नहीं चला रहे हैं। कृपया ओके बटन पर क्लिक करें।" & vbCrLf & "Version: " & sdr("Ver").ToString() & vbCrLf & sdr("Ver_Details").ToString() & vbCrLf & "Latest Version: " & Form3.Label12.Text & vbCrLf & "Application Update Found...")
                                Process.Start(System.IO.Path.Combine(Application.StartupPath(), "AutoAppUpdate.bat"))
                                Application.Exit()
                            End If
                        Else
                            MsgBox("Invalid application." & vbCrLf &
                               "APP ID : " & Form3.Label12.Text & " is not matched.",
                               MsgBoxStyle.Information,
                               "Invalid Application")
                            Application.Exit()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MsgBox("Network issue detected. Please call IT team." & vbCrLf & ex.Message,
               MsgBoxStyle.Critical,
               "Network Error")
            Application.Exit()
        End Try

    End Sub

    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click

        User_id = txtbox_emp_id.Text.Trim()
        user_name = txtbox_password.Text.Trim()

        If User_id <> "" And user_name <> "" Then

            Me.Hide()
            Select_Model.Show()
        Else
            MessageBox.Show(
            "Please enter both Employee ID and Name.",
            "Login Failed",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )
        End If

    End Sub


    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        Dim Mes As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo)
        If Mes = DialogResult.Yes Then
            Application.Exit()
        Else
            Me.Show()
        End If
    End Sub

    Private Sub lbl_change_pass_Click(sender As Object, e As EventArgs) Handles lbl_change_pass.Click
        MessageBox.Show("Change Password feature is not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub lbl_forgot_pass_Click(sender As Object, e As EventArgs) Handles lbl_forgot_pass.Click
        MessageBox.Show("Forgot Password feature is not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub txtbox_emp_id_KeyDown(sender As Object, e As KeyEventArgs) Handles txtbox_emp_id.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtbox_password.Select()
        End If
    End Sub

    Private Sub txtbox_password_KeyDown(sender As Object, e As KeyEventArgs) Handles txtbox_password.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btn_login.Select()
        End If
    End Sub
End Class
