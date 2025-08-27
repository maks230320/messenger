using System;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;



namespace NetworkMessanger
{
    
    public partial class Form1 : Form
    {
        delegate void AddTextDelegate(String text);
        NetSender netSender;
        NetReciever netReciever;
        MessageProcessor messageProcessor;
        string host = "127.0.0.1";
        StreamReader? Reader = null;
        StreamWriter? Writer = null;
        TcpClient client = new TcpClient();
        //async Task SendMessageAsync(StreamWriter writer)
        //{
        //    while (true)
        //    {
        //        string? message = Console.ReadLine();
        //        if (message != null)
        //        {
        //            await writer.WriteLineAsync(message);
        //            await writer.FlushAsync();
        //        }
        //    }
        //}
        async Task ReceiveMessageAsync(StreamReader reader)
        {
            while (true)
            {
                try
                {

                    string message = await reader.ReadLineAsync();
                    if (string.IsNullOrEmpty(message)) continue;
                    string[] splited = message.Split(' ');
                    if (splited[2] == textBox1.Text) {
                        if (splited[1] == "SUCCESS")
                        {
                            if(splited[0] == "REGISTRATION")
                            {
                                SendB.Enabled = true;
                                listBox1.Enabled = true;
                                listBox1.Visible = true;
                                label5.Visible = false;
                                label6.Visible = false;
                                label7.Visible = false;
                                button2.Enabled = false;
                                button2.Visible = false;
                                button3.Enabled = false;
                                button3.Visible = false;
                                textBox1.Enabled = false;
                                textBox1.Visible = false;
                                textBox2.Enabled = false;
                                textBox2.Visible = false;
                            }
                            else if (splited[0] == "ENTER")
                            {
                                SendB.Enabled = true;
                                listBox1.Enabled = true;
                                listBox1.Visible = true;
                                label5.Visible = false;
                                label6.Visible = false;
                                label7.Visible = false;
                                button2.Enabled = false;
                                button2.Visible = false;
                                button3.Enabled = false;
                                button3.Visible = false;
                                textBox1.Enabled = false;
                                textBox1.Visible = false;
                                textBox2.Enabled = false;
                                textBox2.Visible = false;
                            }
                            else if (splited[0] == "HISTORY")
                            {
                                string text = "";
                                for (global::System.Int32 i = 3; i < splited.Length; i++)
                                {
                                    text += splited[i] + " ";
                                }
                                ReceiveTB.Text = text;
                            }
                            
                        }
                        else
                        {
                            MessageBox.Show(splited[0] + " ERROR");
                        }
                    }
                    message = "";
                }
                catch
                {
                    break;
                }
                
            }
        }
        async Task ConnectToServer(string Host, StreamReader? reader, StreamWriter? writer, TcpClient Client, string Action)
        {
            try
            {
                if (!Client.Connected)
                {
                    Client.Connect(Host, 8888);
                }
                    reader = new StreamReader(Client.GetStream());
                    writer = new StreamWriter(Client.GetStream());
                    if (writer is null || reader is null) return;
                    await writer.WriteLineAsync(Action);
                    await writer.FlushAsync();
                    await ReceiveMessageAsync(reader);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            writer?.Close();
            reader?.Close();

        }
        public Form1()
        {
            InitializeComponent();
            netSender = new NetSender();
            netSender.NeedPort += Port_Request;

            netReciever = new NetReciever();
            netReciever.NeedPort += Port_Request;
            netReciever.MessageRecived += NetReciever_MessageRecived;

            messageProcessor = new MessageProcessor();
            messageProcessor.NeedNick += MessageProcessor_NeedNick;
            messageProcessor.NeedSendMessage += MessageProcessor_NeedSendMessage;
            NickTB.Text = ConfigurationManager.AppSettings["nickname"];
            string[] strings = ConfigurationManager.AppSettings["ContactList"].Split('~');
            
            for (int i = 0; i < strings.Length; i++)
            {
                listBox1.Items.Add(strings[i]);
            }
            portNumeric.Value = decimal.Parse(ConfigurationManager.AppSettings["port"]);
            SendB.Enabled = false;
            listBox1.SelectedIndex = 0;
            
        }
        
        
        private void Port_Request(object sender, IntEventArgs e)
        {
            e.Number = int.Parse(ConfigurationManager.AppSettings["port"]);
        }

        private void MessageProcessor_NeedSendMessage(object sender, MessageEventArgs e)
        {
            netSender.Send(e.Text, e.Address);
        }

        private void NetReciever_MessageRecived(object sender, MessageEventArgs e)
        {
            string message = messageProcessor.Process(e.Text, e.Address);
            if (!String.IsNullOrEmpty(message))
                ReceiveTB.BeginInvoke(new AddTextDelegate(PublishMessage), message);
        }

        private void MessageProcessor_NeedNick(object sender, TextEventArgs e)
        {

            e.Text = ConfigurationManager.AppSettings["nickname"];
        }
        private void SendB_Click(object sender, EventArgs e)
        {
            SendTB.Text = SendTB.Text.Replace("\r\n", "");
            
            if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0 && SendTB.Text.Length > 0)
            {

                ConnectToServer(host, Reader, Writer, client, "SEND " + textBox1.Text + " " + listBox1.SelectedItem.ToString()+" "+SendTB.Text);
                SendTB.Text = "";
            }
        }

        void PublishMessage(string message)
        {
            ReceiveTB.Text += message;
            ReceiveTB.ScrollToCaret();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SocketError error = netReciever.Start();
            if (error != SocketError.Success)
            {
                MessageBox.Show(error.ToString());
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            netReciever.Stop();
        }

        bool textSended = false;

        private void SendTB_KeyDown(object sender, KeyEventArgs e)
        {
            if (SendB.Enabled == true)
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    ConnectToServer(host, Reader, Writer, client, "SEND " + textBox1.Text + " " + listBox1.SelectedItem.ToString() + " " + SendTB.Text);
                    SendTB.Text = "";
                }
            }
        }

        private void SendTB_TextChanged(object sender, EventArgs e)
        {
            if (textSended)
            {
                SendTB.Text = String.Empty;
                textSended = false;
            }
        }
        
        

        private void button1_Click(object sender, EventArgs e)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);


            if (portNumeric.Value > 0)
            {
                config.AppSettings.Settings.Remove("port");
                config.AppSettings.Settings.Add("port", portNumeric.Value.ToString());
            }
            else
            {
                MessageBox.Show("Port must be > 0");
            }

            if (NickTB.Text != "")
            {
                config.AppSettings.Settings.Remove("nickname");
                config.AppSettings.Settings.Add("nickname", NickTB.Text);
            }
            else
            {
                MessageBox.Show("Nickname can not be empty");
            }
            config.Save(ConfigurationSaveMode.Full);
            MessageBox.Show("to apply the changes, restart the app");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0)
            {
                string login = textBox1.Text;
                string password = textBox2.Text;
                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings[1].ConnectionString);
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand($"SELECT 1 from Users WHERE login='{login}' AND password={password}", conn);
                    object number = cmd.ExecuteScalar();
                    if (number != null)
                    {
                        SendB.Enabled = true;
                        listBox1.Enabled = true;
                        listBox1.Visible = true;
                        label5.Visible = false;
                        label6.Visible = false;
                        label7.Visible = false;
                        button2.Enabled = false;
                        button2.Visible = false;
                        button3.Enabled = false;
                        button3.Visible = false;
                        textBox1.Enabled = false;
                        textBox1.Visible = false;
                        textBox2.Enabled = false;
                        textBox2.Visible = false;


                    }
                    else
                    {
                        MessageBox.Show("ENTER ERROR " + login);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("ENTER ERROR " + login);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("fields cannot be empty");
            }
        }

        private  void button3_Click(object sender, EventArgs e)
        {
             
            if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0)
            {
                string login = textBox1.Text;
                string password = textBox2.Text;
                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings[1].ConnectionString);
                try
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd1 = new SqlCommand($"SELECT login from Users ", conn);
                        SqlDataReader reader = cmd1.ExecuteReader();
                        if (reader.HasRows)
                        {

                            while (reader.Read())
                            {
                                if (reader.GetValue(0).ToString() == login)
                                {
                                    SendB.Enabled = true;
                                    listBox1.Enabled = true;
                                    listBox1.Visible = true;
                                    label5.Visible = false;
                                    label6.Visible = false;
                                    label7.Visible = false;
                                    button2.Enabled = false;
                                    button2.Visible = false;
                                    button3.Enabled = false;
                                    button3.Visible = false;
                                    textBox1.Enabled = false;
                                    textBox1.Visible = false;
                                    textBox2.Enabled = false;
                                    textBox2.Visible = false;
                                }
                            }
                        }
                        reader.Close();
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("REGISTRATION ERROR " + login);

                    }

                    SqlCommand cmd = new SqlCommand(String.Format("INSERT INTO Users (login, password) VALUES ('{0}', '{1}')", login, password, conn));
                    cmd.Connection = conn;
                    int number = cmd.ExecuteNonQuery();

                    MessageBox.Show("REGISTRATION SUCCESS " + login);
                }
                catch (Exception)
                {
                    MessageBox.Show("REGISTRATION ERROR " + login);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("fields cannot be empty");
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox3.Text != "")
            {
                
                try
                {
                    listBox1.Items.Add(textBox3.Text);
                    MessageBox.Show("User Added");
                    string cm = ConfigurationManager.AppSettings["ContactList"] += $"~{listBox1.Items[listBox1.Items.Count - 1]}";
                    cm = cm.Replace("~~", "~");
                    Configuration config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
                    config.AppSettings.Settings.Remove("ContactList");
                    config.AppSettings.Settings.Add("ContactList", cm);
                    config.Save(ConfigurationSaveMode.Full);
                    textBox3.Text = "";
                }
                catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                finally {  }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                ReceiveTB.Text = "";
                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings[1].ConnectionString);
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand($"SELECT sender , reciver , message from Messages ", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {

                        while (reader.Read())
                        {
                            if ((reader.GetValue(0).ToString() == textBox1.Text && reader.GetValue(1).ToString() == listBox1.SelectedItem.ToString())
                                || (reader.GetValue(1).ToString() == textBox1.Text && reader.GetValue(0).ToString() == listBox1.SelectedItem.ToString()))
                            {
                                ReceiveTB.Text += $"{reader.GetValue(0).ToString()}: {reader.GetValue(2).ToString()}\r\n";
                            }
                        }
                        
                    }
                }
                catch (Exception)
                {
                    
                }
                finally { conn.Close(); }

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
                string sel = listBox1.SelectedItem.ToString();
                ConnectToServer(host, Reader, Writer, client, "DELETE " + textBox1.Text + " " + sel);
                try
                {
                    
                    MessageBox.Show("User Removed");
                    string cm = ConfigurationManager.AppSettings["ContactList"].Replace(sel, "");
                    Configuration config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
                    config.AppSettings.Settings.Remove("ContactList");
                    config.AppSettings.Settings.Add("ContactList", cm);
                    config.Save(ConfigurationSaveMode.Full);
                    listBox1.Items.Remove(sel);
                    textBox3.Text = "";
                for (int i = 0; i < listBox1.Items.Count; i++)
                {
                    if (listBox1.Items[i].ToString() == "")
                    {
                        listBox1.Items.Remove(listBox1.Items[i]);
                    }
                }
                return;
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            
        }
    }
    
}

