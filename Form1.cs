using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.IO;
using System.Reflection.PortableExecutable;

namespace CombiMatrix
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pbMain_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                tbMain.Text = fbd.SelectedPath;
            }
        }

        private void pbTag_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                tbTag.Text = fbd.SelectedPath;
            }
        }

        private void pbOutPut_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                tbSave.Text = fbd.SelectedPath;
            }
        }

        private void pbTagList_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = false;
            ofd.Filter = "CSV Files|*.csv|All Files|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                tbTagList.Text = ofd.FileName;
            }
        }

        private void btMerge_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(tbMain.Text) || !Directory.Exists(tbTag.Text) || !Directory.Exists(tbSave.Text))
            {
                MessageBox.Show("The specified directory does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!File.Exists(tbTagList.Text))
            {
                MessageBox.Show("The specified tag list file does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Get all PDF files in the directory
            string[] MainpdfFiles = Directory.GetFiles(tbMain.Text, "*.pdf", SearchOption.AllDirectories);
            string[] TagpdfFiles = Directory.GetFiles(tbTag.Text, "*.pdf", SearchOption.AllDirectories);

            //create dictionary
            Dictionary<string, string> fileDictionary = TagpdfFiles.ToDictionary(fullPath => fullPath,
                                                fullPath =>
                                                    Path.GetFileNameWithoutExtension(fullPath)
                                                        .Replace("-", "")
                                                        .Replace(" ", "")
                                            );

            //Get tags from CSV
            List<List<string>> tagsPerLine = File.ReadAllLines(tbTagList.Text)
                                                 .Select(line => line
                                                     .Split(',')
                                                     .Select(t => t.Trim())
                                                     .Where(t => !string.IsNullOrWhiteSpace(t))
                                                     .ToList())
                                                 .ToList();

            //Process each line of tags
            foreach (List<string> tags in tagsPerLine)
            {
                List<string> files = new List<string>();

                string mainFile = "";

                foreach (string tag in tags)
                {
                    string cleanTag = tag.Replace("-", "");


                    if (tag.Contains("-") && mainFile == "")
                    {
                        string filePath = MainpdfFiles.FirstOrDefault(f => Path.GetFileName(f).Contains(tag + ".pdf"));
                        if (filePath != null)
                        {
                            files.Add(filePath);                          
                                mainFile = Path.Combine(tbSave.Text, Path.GetFileName(filePath));

                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        

                        string filePath = fileDictionary.FirstOrDefault(kvp => kvp.Value.Equals(cleanTag.Replace(" ", ""), StringComparison.OrdinalIgnoreCase)).Key;
                        string ftag = cleanTag.Replace(" ", "");
                        if (filePath != null)
                            files.Add(filePath);
                    }
                }

                if (files.Count == 0 || mainFile == "")
                    continue;

                PdfDocument outputDocument = new PdfDocument();

                foreach (string file in files)
                {
                    PdfDocument input = PdfReader.Open(file, PdfDocumentOpenMode.Import);
                    for (int i = 0; i < input.PageCount; i++)
                    {
                        outputDocument.AddPage(input.Pages[i]);
                    }
                    Console.WriteLine(file);
                }
                outputDocument.Save(mainFile);
            }
        }
    }
}
