using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class CS : System.Web.UI.Page
{
protected void Page_Load(object sender, EventArgs e)
{
    DataTable pingResults = new DataTable();
    pingResults.Columns.AddRange(new DataColumn[] {
                new DataColumn("Date", typeof(DateTime)),
                new DataColumn("IP", typeof(string)),
                new DataColumn("MacAddress",typeof(string)),
                new DataColumn("MachineName",typeof(string)),
                new DataColumn("Message",typeof(string)),
                new DataColumn("Emp_Name",typeof(string))});
    try
    {
        pingResults.Clear();

        List<Employee> employees = GetDetails();
            
        for (int i = 0; i < employees.Count; i++)
        {
            Ping ping = new Ping();
            PingReply pingReply = ping.Send(employees[i].ipAddress);
            string message = (pingReply.Status == IPStatus.Success) ? "On" : "Off";
            lock (pingResults.Rows.SyncRoot)
            {
                pingResults.Rows.Add(DateTime.Now, employees[i].ipAddress, GetMacAddress(employees[i].ipAddress), GetMachineName(employees[i].ipAddress), message, employees[i].Emp_Name);
            }
            Thread.Sleep(1000);
        }
        GridView1.DataSource = pingResults;
        GridView1.DataBind();

    }
    catch (Exception ex)
    {

    }
}

public class Employee
{
    public string ipAddress { get; set; }

    public string Emp_Name { get; set; }
}


private List<Employee> GetDetails()
{
    List<Employee> employees = new List<Employee>();
    string cs = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
    using (SqlConnection con = new SqlConnection(cs))
    {
        using (SqlCommand cmd = new SqlCommand("SELECT emp_nm,ip_add FROM emp_ip", con))
        {
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            while (sdr.Read())
            {
                employees.Add(new Employee
                {
                    Emp_Name = sdr["emp_nm"].ToString(),
                    ipAddress = sdr["ip_add"].ToString()
                });
            }
            con.Close();
        }
    }

    return employees;
}

public string GetMacAddress(string ipAddress)
{
    string macAddress = string.Empty;
    System.Diagnostics.Process pProcess = new System.Diagnostics.Process();
    pProcess.StartInfo.FileName = "arp";
    pProcess.StartInfo.Arguments = "-a " + ipAddress;
    pProcess.StartInfo.UseShellExecute = false;
    pProcess.StartInfo.RedirectStandardOutput = true;
    pProcess.StartInfo.CreateNoWindow = true;
    pProcess.Start();
    string strOutput = pProcess.StandardOutput.ReadToEnd();
    string[] substrings = strOutput.Split('-');
    if (substrings.Length >= 8)
    {
        macAddress = substrings[3].Substring(Math.Max(0, substrings[3].Length - 2))
                    + "-" + substrings[4] + "-" + substrings[5] + "-" + substrings[6]
                    + "-" + substrings[7] + "-"
                    + substrings[8].Substring(0, 2);
        return macAddress;
    }
    else
    {
        return "not found";
    }
}

private string GetMachineName(string ipAdress)
{
    string machineName = string.Empty;
    try
    {
        IPHostEntry hostEntry = Dns.GetHostEntry(ipAdress);
        machineName = hostEntry.HostName;
    }
    catch (Exception ex)
    {

    }
    return machineName;
}
protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
{
    if (e.Row.RowType == DataControlRowType.DataRow)
    {
        if (!string.IsNullOrEmpty(e.Row.Cells[4].Text))
        {
            if (e.Row.Cells[4].Text == "On")
            {
                e.Row.Cells[4].ForeColor = System.Drawing.Color.Black;
                e.Row.Cells[4].BackColor = System.Drawing.Color.Green;
            }
            else
            {
                e.Row.Cells[4].ForeColor = System.Drawing.Color.Black;
                e.Row.Cells[4].BackColor = System.Drawing.Color.Red;
            }
        }
    }
}
}