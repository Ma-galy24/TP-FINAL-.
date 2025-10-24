Imports MySql.Data.MySqlClient

Public Class Ingresar
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Dim cliente, correo As String
    Dim ID, Telefono As Integer
    Dim conex As New MySqlConnection("server=localhost;user id=root;password=;database=bd-ventas")

    Private Sub Ingresar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
    End Sub

    Dim com As MySqlCommand
    Private Sub DgvVentas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvVentas.CellContentClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DgvVentas.Rows(e.RowIndex)
            ID = fila.Cells("ID").Value
            cliente = fila.Cells("Cliente").Value.ToString
            Telefono = fila.Cells("Telefono").Value
            correo = fila.Cells("Correo").Value.ToString
        End If
    End Sub
    Public Sub CargarDatos()
        Try
            conex.Open()
            Dim consulta As String = "SELECT * FROM CLIENTES"
            Dim adaptador As New MySqlDataAdapter(consulta, conex)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            DgvVentas.DataSource = tabla
        Catch ex As Exception
            Return
        Finally
            conex.Close()
        End Try
    End Sub
End Class