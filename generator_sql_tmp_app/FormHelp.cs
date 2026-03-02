namespace generator_sql_tmp_app;

public partial class FormHelp : Form
{
    public FormHelp()
    {
        InitializeComponent();
        richTextBox1.Text = "{set nameToReplace int}\n{set nameToReplace 'string'}\n[nameToReplace]\n\n{loop n i max}text{n}{/loop}\n{noFirst}text{/noFirst}\n{noLast}text{/noLast}\n{LastLoop}\n{if}\n{oneline}text{/oneline}";
    }
}