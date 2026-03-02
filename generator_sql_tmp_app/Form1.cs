namespace generator_sql_tmp_app;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        var version = Application.ProductVersion.Split('+')[0];
        Text += $" v{version}"; 
    }

    private void button1_Click(object sender, EventArgs e)
    {
        
        try
        {
            Convertor convertor = new Convertor(rtbInput.Text);
            rtbOutput.Text = convertor.Render();
           
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception); 
        }
    }

    private void button2_Click(object sender, EventArgs e)
    {
       new FormHelp().Show();
    }
}