
SQL File Splitter is a simple WInForms app that splits large SQL Files into chunks. The default chunk size is 50,000 lines, although you can change it.

This is a .NET 10 project. You can use Visual Studio 2022 or Visual Studio 2026 to run this project. 
Make sure you have Desktop Development (WinForms, WPF) enabled in your Visual Studio setup.
If you use Visual Studio 2022, you must have Visual Studio 2026 installed, or more specifically, .NET 10 installed.

# Note
The first version is designed for one table only per file.

Background: Recently the person that sits in my chair deleted my local copy of my work database. When I export the files from our production server
the files are so large SQL Server cannot execute them. I have 128 gigs of memory and I would run out of memory. 
SQL File Splitter splits files into manageable sizes.

# Usage

1. Export your data from SSMS

Select the database, Right Click - Tasks - Generate Scripts.

Select one or more tables. Make sure to select 'Seperate File Per Object'. This will put each table in its own file.

2. Clone this project and run it.

3. Select the SQL File To Split.

4. Create a folder to be your output folder. Select this folder as your output folder.

5. (Optional) Change the Chunk Size. 50,000 is all that has been tested.

6. Click the Split Files button. 

You should see a message box listing the number of chunks.

# Known Issues
SQL File Splitter will attempt to determine if your table is Identity Insert or not. If it finds the text SET IDENTITY_INSERT,
then it will add this to each file

SET IDENTITY_INSERT [dbo].[TableName] ON 

And at the bottom of each file

SET IDENTITY_INSERT [dbo].[TableName] Off

I could have made this a little smarter, and not added the SET IDENTITY_INSERT [dbo].[TableName] ON to the top of the file,
since the first file will already have this. If I ever need this again I may make it smarter. 

This is a tool meant to be run by developers, so there is minimal error handing and user proofing. 

Always use caution when working with SQL Server.


