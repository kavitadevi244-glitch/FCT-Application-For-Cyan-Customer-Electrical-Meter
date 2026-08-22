Public Class Form4
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        software_details()
    End Sub

    Private Sub software_details()
        table.Rows.Add(10)
        For i As Integer = 0 To 9
            table.Rows(i).Cells(0).Value = (i + 1).ToString()
        Next

        table.Rows(0).Cells(1).Value = "GW 3 Phase Box Testing"
        table.Rows(0).Cells(2).Value = "1.0.1"
        table.Rows(0).Cells(3).Value = "Initial release"
        table.Rows(0).Cells(4).Value = "25.02.2026"

        table.Rows(1).Cells(1).Value = "GW 3 Phase Box Testing"
        table.Rows(1).Cells(2).Value = "1.0.2"
        table.Rows(1).Cells(3).Value = "Added Sim Test Option, PSU Sr. No. Verification, EUI unvalid Verification"
        table.Rows(1).Cells(4).Value = "27.02.2026"

        table.Rows(2).Cells(1).Value = "GW 3 Phase Box Testing"
        table.Rows(2).Cells(2).Value = "1.0.5"
        table.Rows(2).Cells(3).Value = "Change min_Limit For TP15/16 with Thermister and battery-before 2.9, after, 2.8 and Sim Test Button on Individual"
        table.Rows(2).Cells(4).Value = "06.03.2026"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
    End Sub
End Class