Public Class Form1
    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub calculate_Click(sender As Object, e As EventArgs) Handles calculate.Click
        Try
            Dim mon As Double = If(monday.Text = "", 0, Convert.ToDecimal(monday.Text))
            Dim tue As Double = If(tuesday.Text = "", 0, Convert.ToDecimal(tuesday.Text))
            Dim wed As Double = If(wednesday.Text = "", 0, Convert.ToDecimal(wednesday.Text))
            Dim thu As Double = If(thursday.Text = "", 0, Convert.ToDecimal(thursday.Text))
            Dim fri As Double = If(friday.Text = "", 0, Convert.ToDecimal(friday.Text))
            Dim sat As Double = If(saturday.Text = "", 0, Convert.ToDecimal(saturday.Text))
            Dim sun As Double = If(sunday.Text = "", 0, Convert.ToDecimal(sunday.Text))
            Dim totalexpenses As Decimal = mon + tue + wed + thu + fri + sat + sun
            total.Text = "Total Expenses: " & totalexpenses.ToString()

        Catch ex As Exception
            MessageBox.Show("Please enter valid numeric values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
