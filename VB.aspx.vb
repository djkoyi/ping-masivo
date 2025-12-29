
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Threading
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Partial Class VB
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim pingResults As DataTable = New DataTable()
        pingResults.Columns.AddRange(New DataColumn() {New DataColumn("Date", GetType(DateTime)), New DataColumn("IP", GetType(String)), New DataColumn("MacAddress", GetType(String)), New DataColumn("MachineName", GetType(String)), New DataColumn("Message", GetType(String)), New DataColumn("Emp_Name", GetType(String))})

        'Try
        pingResults.Clear()
            Dim employees As List(Of Employee) = GetDetails()

            For i As Integer = 0 To employees.Count - 1
                Dim ping As Ping = New Ping()
                Dim pingReply As PingReply = ping.Send(employees(i).ipAddress)
                Dim message As String = If((pingReply.Status = IPStatus.Success), "On", "Off")

                SyncLock pingResults.Rows.SyncRoot
                    pingResults.Rows.Add(DateTime.Now, employees(i).ipAddress, GetMacAddress(employees(i).ipAddress), GetMachineName(employees(i).ipAddress), message, employees(i).Emp_Name)
                End SyncLock

                Thread.Sleep(1000)
            Next

            GridView1.DataSource = pingResults
            GridView1.DataBind()
        'Catch ex As Exception
        'End Try
    End Sub

    Public Class Employee
        Public Property ipAddress As String
        Public Property Emp_Name As String
    End Class

    Private Function GetDetails() As List(Of Employee)
        Dim employees As List(Of Employee) = New List(Of Employee)()
        Dim cs As String = ConfigurationManager.ConnectionStrings("constr").ConnectionString
        Using con As SqlConnection = New SqlConnection(cs)
            Using cmd As SqlCommand = New SqlCommand("SELECT [MODELO],[IP] FROM [Impresora]", con)
                con.Open()
                Dim sdr As SqlDataReader = cmd.ExecuteReader()
                While sdr.Read()
                    employees.Add(New Employee With {
                .Emp_Name = sdr("MODELO").ToString(),
                .ipAddress = sdr("IP").ToString()
            })
                End While
                con.Close()
            End Using
        End Using

        Return employees
    End Function

    Public Function GetMacAddress(ByVal ipAddress As String) As String
        Dim macAddress As String = String.Empty
        Dim pProcess As System.Diagnostics.Process = New System.Diagnostics.Process()
        pProcess.StartInfo.FileName = "arp"
        pProcess.StartInfo.Arguments = "-a " & ipAddress
        pProcess.StartInfo.UseShellExecute = False
        pProcess.StartInfo.RedirectStandardOutput = True
        pProcess.StartInfo.CreateNoWindow = True
        pProcess.Start()
        Dim strOutput As String = pProcess.StandardOutput.ReadToEnd()
        Dim substrings As String() = strOutput.Split("-"c)

        If substrings.Length >= 8 Then
            macAddress = substrings(3).Substring(Math.Max(0, substrings(3).Length - 2)) & "-" & substrings(4) & "-" & substrings(5) & "-" & substrings(6) & "-" & substrings(7) & "-" & substrings(8).Substring(0, 2)
            Return macAddress
        Else
            Return "not found"
        End If
    End Function

    Private Function GetMachineName(ByVal ipAdress As String) As String
        Dim machineName As String = String.Empty

        Try
            Dim hostEntry As IPHostEntry = Dns.GetHostEntry(ipAdress)
            machineName = hostEntry.HostName
        Catch ex As Exception
        End Try

        Return machineName
    End Function

    Protected Sub OnRowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            If Not String.IsNullOrEmpty(e.Row.Cells(4).Text) Then
                If e.Row.Cells(4).Text = "On" Then
                    e.Row.Cells(4).ForeColor = System.Drawing.Color.Black
                    e.Row.Cells(4).BackColor = System.Drawing.Color.Green
                Else
                    e.Row.Cells(4).ForeColor = System.Drawing.Color.Black
                    e.Row.Cells(4).BackColor = System.Drawing.Color.Red
                End If
            End If
        End If
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub
End Class
