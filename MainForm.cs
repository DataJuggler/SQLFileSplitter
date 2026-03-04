

#region using statements

using DataJuggler.UltimateHelper;
using DataJuggler.UltimateHelper.Objects;
using DataJuggler.Win.Controls;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

#endregion

namespace SQLFileSplitter
{

    #region class MainForm
    /// <summary>
    /// This class is the MainForm for this object
    /// </summary>
    public partial class MainForm : Form
    {

        #region Private Variables
        #endregion

        #region Constructor
        /// <summary>
        /// Create a new instance of a 'MainForm' object.
        /// </summary>
        public MainForm()
        {
            // Create Controls
            InitializeComponent();

            // Perform initializations for this object
            Init();
        }
        #endregion

        #region Events

            #region SplitFilesButton_Click(object sender, EventArgs e)
            /// <summary>
            /// event is fired when the 'SplitFilesButton' is clicked.
            /// </summary>
            private void SplitFilesButton_Click(object sender, EventArgs e)
            {
                // this version is only for 1 table inserts in the file. 
                bool identityInsert = false;
                int index = 0;
                int chunkSize = SplitNumberControl.IntValue;
                StringBuilder sb = new StringBuilder();
                string identityInsertOn = "SET IDENTITY_INSERT TableName ON";
                string identityInsertOff = "SET IDENTITY_INSERT TableName OFF";
                string tableName = "";
                string outputFolder = OutputFolderSelector.Text;
                int chunksWritten = 0;

                // get the text
                string path = SQLFileSelector.Text;

                // get the textLines
                List<TextLine> lines = TextHelper.GetTextLinesFromFile(path);

                // If the lines collection exists and has one or more items
                if (ListHelper.HasOneOrMoreItems(lines))
                {
                    // check if this file contains IdentityInsert
                    identityInsert = lines.Any(l => l.Text.Contains("SET IDENTITY_INSERT"));

                    // get the FirstLine
                    TextLine firstLine = lines.FirstOrDefault(x => x.Text.Contains("SET IDENTITY_INSERT"));
                    
                    // If the firstLine object exists
                    if (NullHelper.Exists(firstLine))
                    {
                        // this does contain "SET IDENTITY INSERT"
                        identityInsert = true;

                        // is this a match
                        var match = Regex.Match(firstLine.Text, @"SET\s+IDENTITY_INSERT\s+(?<table>\[[^\]]+\]\.\[[^\]]+\])",  RegexOptions.IgnoreCase);

                        // if there is a match
                        if (match.Success)
                        {
                            // set the tableName
                            tableName = match.Groups["table"].Value;

                            // Set the identityInsertOn and identityInsertOff values
                            identityInsertOn = identityInsertOn.Replace("TableName", tableName);
                            identityInsertOff = identityInsertOff.Replace("TableName", tableName);
                        }

                        // get the index
                        index = firstLine.Index + 1;
                    }
                    else
                    {
                        // we need to find a line that has an insert statement
                        TextLine insertLine = lines.FirstOrDefault(x => x.Text.StartsWith("INSERT"));

                         // If the insertLine object exists
                        if (NullHelper.Exists(insertLine))
                        {
                            var insertMatch = Regex.Match(insertLine.Text, @"INSERT\s+(?<table>\[[^\]]+\]\.\[[^\]]+\])", RegexOptions.IgnoreCase);

                            // if there is a match
                            if (insertMatch.Success)
                            {
                                // set the tableName
                                tableName = insertMatch.Groups["table"].Value;
                            }   
                        }
                    }

                    // split into chunks
                    List<List<TextLine>> chunks = lines.Chunk(chunkSize).Select(chunk => chunk.ToList()).ToList();

                    // If the chunks collection exists and has one or more items
                    if (ListHelper.HasOneOrMoreItems(chunks))
                    {
                        // iterate the chunks
                        for (int x = 0; x < chunks.Count; x++)
                        {
                            sb = new StringBuilder();

                            // if the value for identityInsert is true
                            if (identityInsert)
                            {
                                // Turn On Identity Insert
                                sb.Append(identityInsertOn);
                                sb.Append(Environment.NewLine);

                                // Add a blank line
                                sb.Append(Environment.NewLine);
                            }

                            // get the text for this chunk
                            string chunkText = TextHelper.ExportTextLines(chunks[x]);

                           // if the value for identityInsert is true
                           if (identityInsert)
                           {
                                // add a blank line
                                sb.Append(Environment.NewLine);

                                // add the insert lines in this block
                                sb.Append(chunkText);

                                // add a blank line
                                sb.Append(Environment.NewLine);

                                // Turn Off Identity Insert
                                sb.Append(identityInsertOff);
                                sb.Append(Environment.NewLine);
                           }
                           else
                           {
                                // add the insert lines in this block
                                sb.Append(chunkText);
                           }

                           // get the text to write                           
                           string documentText = sb.ToString();

                           // set the fileName
                           string fileName = "File" + (x + 1)  + ".sql";

                           // get the fullPath
                           string outputFilePath = Path.Combine(outputFolder, fileName);

                           // Write out the text
                           File.WriteAllText(outputFilePath, documentText);

                           // Increment the value for chunksWritten
                           chunksWritten++;
                        }
                    }

                    // Show the results
                    MessageBox.Show("Chunks Written:" + chunksWritten, "Finished");
                }
            }
            #endregion
        
        #endregion

        #region Methods

            #region Init()
            /// <summary>
            ///  This method performs initializations for this object.
            /// </summary>
            public void Init()
            {
                // defaults while testing                
                SplitNumberControl.Text = "50000";
            }
            #endregion
            
        #endregion

        #region Properties

        #endregion
    }
    #endregion

}
