Public Class Form1
    Dim mili
    Dim tiempo_crono As Integer = 0
    Dim boton_start As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load





        '   Dim mili = If tiempo_crono = 100 Then tiempo_crono / 100
        '       Dim residuo As Integer = mili Mod 100





        'lisegundos As Integer / 100
        'residuo As Integer = mili Mod 100
        'segundos.Text = resultado.ToString()

        '  End If

        ' Dim resultado As Integer = numero1 / 100
        ' Dim residuo As Integer = numero1 Mod 100
        ' segundos.Text = resultado.ToString() & " : " & residuo.ToString()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        tiempo_crono = tiempo_crono + 1
        mili = tiempo_crono / 100
        milisegundos.Text = tiempo_crono.ToString()
        Dim resultado As Integer = mili Mod 100
        Dim residuo As Integer = mili Mod 100
        segundos.Text = resultado.ToString()
        milisegundos.Text = mili Mod 100
        minutos.Text = 


        '  milisegundos.Text = residuo
    End Sub

    Private Sub start_Click(sender As Object, e As EventArgs) Handles start.Click


        If boton_start = False Then
            Timer1.Enabled = True
            boton_start = True
            start.Text = "Stop"
        ElseIf boton_start = True Then
            Timer1.Enabled = False
            boton_start = False
            start.Text = "Start"
        End If

    End Sub

    Private Sub reset_Click(sender As Object, e As EventArgs) Handles reset.Click
        tiempo_crono = 0
        Timer1.Enabled = False
        milisegundos.Text = 0
        segundos.Text = 0
        minutos.Text = 0
    End Sub

    Private Sub milisegundos_Click(sender As Object, e As EventArgs) Handles milisegundos.Click

    End Sub
End Class
