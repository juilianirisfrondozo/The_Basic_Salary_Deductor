Public Class BasicSalary


    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged



    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim employeeName As String
        Dim grossSalary As Decimal
        Dim deductionRate As Decimal
        Dim totalDeduction As Decimal
        Dim netSalary As Decimal


        employeeName = TaxComboBox.Text


        If Decimal.TryParse(TextBox2.Text, grossSalary) = False Then
            MessageBox.Show("Please enter a valid numeric value for Basic Salary.")
            Exit Sub
        End If


        If ComboBox1.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a Deduction Type.")
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(TaxComboBox.Text) OrElse
           String.IsNullOrWhiteSpace(TextBox2.Text) Then
            MessageBox.Show("Please fill in all the textboxes before proceeding.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub

        End If

        employeeName = TaxComboBox.Text

        If Decimal.TryParse(TextBox2.Text, grossSalary) = False Then
            MessageBox.Show("Please enter a valid numeric value for Basic Salary.")
            Exit Sub

        End If

        If grossSalary < 0 Then
            MessageBox.Show("Basic Salary cannot be negative. Please enter a positive value.")
            TextBox2.Clear()
            Exit Sub
        End If


        If ComboBox1.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a Deduction Type.")
            Exit Sub
        End If

        If ComboBox1.SelectedItem.ToString() = "None" Then
            deductionRate = 0
        ElseIf ComboBox1.SelectedItem.ToString() = "Standard Tax" Then
            deductionRate = 0.1D
        ElseIf ComboBox1.SelectedItem.ToString() = "High Tax" Then
            deductionRate = 0.15D
        Else
            MessageBox.Show("Invalid Deduction Type selected.")
            Exit Sub
        End If

        totalDeduction = grossSalary * deductionRate
        netSalary = grossSalary - totalDeduction

        Label1.Text = grossSalary.ToString("C2")
        Label2.Text = totalDeduction.ToString("C2")
        Label3.Text = netSalary.ToString("C2")
    End Sub

    Private Sub BasicSalary_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("None")
        ComboBox1.Items.Add("Standard Tax")
        ComboBox1.Items.Add("High Tax")
        ComboBox1.SelectedIndex = 0

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If MsgBox("Are you sure you want to EXIT this program", MsgBoxStyle.YesNo, "EXIT THE PROGRAM") = vbYes Then
            End
        End If
    End Sub
End Class