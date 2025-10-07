
Imports System.Collections.Generic

    Public Class Form1


    Dim students As New List(Of String) From {
        "Joseph", "Jermaine", "Emmanuel", "Ashleymar", "Coco",
        "Benson", "Gabriel", "Louie", "Neil", "Jan"
    }

    Dim attendance As New Dictionary(Of String, String)

        Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        For Each s In students
                lstStudents.Items.Add(s)
                attendance(s) = "Absent"
            Next
        End Sub

        Private Sub btnMarkPresent_Click(sender As Object, e As EventArgs) Handles btnMarkPresent.Click
            If lstStudents.SelectedItem IsNot Nothing Then
                Dim selectedStudent As String = lstStudents.SelectedItem.ToString()
                attendance(selectedStudent) = "Present"
                lblStatus.Text = selectedStudent & " marked Present."
            Else
                lblStatus.Text = "Please select a student."
            End If
        End Sub

        Private Sub btnMarkAbsent_Click(sender As Object, e As EventArgs) Handles btnMarkAbsent.Click
            If lstStudents.SelectedItem IsNot Nothing Then
                Dim selectedStudent As String = lstStudents.SelectedItem.ToString()
                attendance(selectedStudent) = "Absent"
                lblStatus.Text = selectedStudent & " marked Absent."
            Else
                lblStatus.Text = "Please select a student."
            End If
        End Sub

        Private Sub btnViewAttendance_Click(sender As Object, e As EventArgs) Handles btnViewAttendance.Click
            Dim record As String = "Attendance Records:" & Environment.NewLine
            For Each kvp In attendance
                record &= kvp.Key & ": " & kvp.Value & Environment.NewLine
            Next
            MessageBox.Show(record, "Attendance Tracker")
        End Sub

    End Class
