Imports System.IO

Public Class Form1
    Private currentFilePath As String = ""
    Private isFileSaved As Boolean = True
    Private isDarkMode As Boolean = False
    Private recentFiles As New List(Of String)
    Private Const MaxRecentFiles As Integer = 5
    Private autoSaveEnabled As Boolean = True

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadRecentFiles()
        UpdateRecentFilesMenu()
        UpdateStatusBar()
    End Sub

    Private Sub NewToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NewToolStripMenuItem.Click
        If Not CheckSaveChanges() Then Return

        RichTextBox1.Clear()
        currentFilePath = ""
        isFileSaved = True
        Me.Text = "Text Editor - Untitled"
        ToolStripStatusLabel1.Text = "New file created"
    End Sub

    Private Sub OpenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem.Click
        If Not CheckSaveChanges() Then Return

        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            OpenFile(OpenFileDialog1.FileName)
        End If
    End Sub

    Private Sub OpenFile(filePath As String)
        Try
            If Path.GetExtension(filePath).ToLower() = ".rtf" Then
                RichTextBox1.LoadFile(filePath, RichTextBoxStreamType.RichText)
            Else
                RichTextBox1.Text = File.ReadAllText(filePath)
            End If

            currentFilePath = filePath
            isFileSaved = True
            Me.Text = "Text Editor - " & Path.GetFileName(filePath)
            ToolStripStatusLabel1.Text = "File opened successfully"
            AddToRecentFiles(filePath)
        Catch ex As Exception
            MessageBox.Show("Error opening file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SaveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem.Click
        SaveFile()
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveAsToolStripMenuItem.Click
        SaveFileAs()
    End Sub

    Private Function SaveFile() As Boolean
        If String.IsNullOrEmpty(currentFilePath) Then
            Return SaveFileAs()
        Else
            Return SaveFileToPath(currentFilePath)
        End If
    End Function

    Private Function SaveFileAs() As Boolean
        If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
            Return SaveFileToPath(SaveFileDialog1.FileName)
        End If
        Return False
    End Function

    Private Function SaveFileToPath(filePath As String) As Boolean
        Try
            If Path.GetExtension(filePath).ToLower() = ".rtf" Then
                RichTextBox1.SaveFile(filePath, RichTextBoxStreamType.RichText)
            Else
                File.WriteAllText(filePath, RichTextBox1.Text)
            End If

            currentFilePath = filePath
            isFileSaved = True
            Me.Text = "Text Editor - " & Path.GetFileName(filePath)
            ToolStripStatusLabel1.Text = "File saved successfully"
            AddToRecentFiles(filePath)
            Return True
        Catch ex As Exception
            MessageBox.Show("Error saving file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        If CheckSaveChanges() Then
            RichTextBox1.Clear()
            currentFilePath = ""
            isFileSaved = True
            Me.Text = "Text Editor - Untitled"
            ToolStripStatusLabel1.Text = "File closed"
        End If
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub UndoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UndoToolStripMenuItem.Click
        If RichTextBox1.CanUndo Then
            RichTextBox1.Undo()
            ToolStripStatusLabel1.Text = "Undo completed"
        End If
    End Sub

    Private Sub RedoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RedoToolStripMenuItem.Click
        If RichTextBox1.CanRedo Then
            RichTextBox1.Redo()
            ToolStripStatusLabel1.Text = "Redo completed"
        End If
    End Sub

    Private Sub CutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CutToolStripMenuItem.Click
        RichTextBox1.Cut()
        ToolStripStatusLabel1.Text = "Text cut to clipboard"
    End Sub

    Private Sub CopyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CopyToolStripMenuItem.Click
        RichTextBox1.Copy()
        ToolStripStatusLabel1.Text = "Text copied to clipboard"
    End Sub

    Private Sub PasteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PasteToolStripMenuItem.Click
        RichTextBox1.Paste()
        ToolStripStatusLabel1.Text = "Text pasted from clipboard"
    End Sub

    Private Sub SelectAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelectAllToolStripMenuItem.Click
        RichTextBox1.SelectAll()
        ToolStripStatusLabel1.Text = "All text selected"
    End Sub

    Private Sub FindToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FindToolStripMenuItem.Click
        Dim findText As String = InputBox("Enter text to find:", "Find")
        If Not String.IsNullOrEmpty(findText) Then
            Dim startIndex As Integer = RichTextBox1.SelectionStart + RichTextBox1.SelectionLength
            Dim foundIndex As Integer = RichTextBox1.Find(findText, startIndex, RichTextBoxFinds.None)

            If foundIndex = -1 AndAlso startIndex > 0 Then
                foundIndex = RichTextBox1.Find(findText, 0, RichTextBoxFinds.None)
            End If

            If foundIndex >= 0 Then
                RichTextBox1.SelectionStart = foundIndex
                RichTextBox1.SelectionLength = findText.Length
                RichTextBox1.Focus()
                ToolStripStatusLabel1.Text = "Text found"
            Else
                MessageBox.Show("Text not found.", "Find", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ToolStripStatusLabel1.Text = "Text not found"
            End If
        End If
    End Sub

    Private Sub ReplaceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReplaceToolStripMenuItem.Click
        Dim findText As String = InputBox("Enter text to find:", "Find and Replace")
        If String.IsNullOrEmpty(findText) Then Return

        Dim replaceText As String = InputBox("Enter replacement text:", "Find and Replace")

        Dim result As DialogResult = MessageBox.Show("Replace all occurrences?", "Replace", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Dim count As Integer = 0
            Dim currentPos As Integer = 0

            While currentPos < RichTextBox1.Text.Length
                Dim foundIndex As Integer = RichTextBox1.Find(findText, currentPos, RichTextBoxFinds.None)
                If foundIndex >= 0 Then
                    RichTextBox1.SelectionStart = foundIndex
                    RichTextBox1.SelectionLength = findText.Length
                    RichTextBox1.SelectedText = replaceText
                    count += 1
                    currentPos = foundIndex + replaceText.Length
                Else
                    Exit While
                End If
            End While

            MessageBox.Show($"Replaced {count} occurrence(s).", "Replace", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ToolStripStatusLabel1.Text = $"Replaced {count} occurrence(s)"
        ElseIf result = DialogResult.No Then
            Dim startIndex As Integer = RichTextBox1.SelectionStart
            Dim foundIndex As Integer = RichTextBox1.Find(findText, startIndex, RichTextBoxFinds.None)

            If foundIndex >= 0 Then
                RichTextBox1.SelectionStart = foundIndex
                RichTextBox1.SelectionLength = findText.Length
                RichTextBox1.SelectedText = replaceText
                RichTextBox1.Focus()
                ToolStripStatusLabel1.Text = "Text replaced"
            Else
                MessageBox.Show("Text not found.", "Replace", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Sub ArialToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ArialToolStripMenuItem.Click
        RichTextBox1.Font = New Font("Arial", 11)
        ToolStripStatusLabel1.Text = "Font changed to Arial"
    End Sub

    Private Sub ConsolaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConsolaToolStripMenuItem.Click
        RichTextBox1.Font = New Font("Consolas", 11)
        ToolStripStatusLabel1.Text = "Font changed to Consolas"
    End Sub

    Private Sub TimesNewRomanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TimesNewRomanToolStripMenuItem.Click
        RichTextBox1.Font = New Font("Times New Roman", 11)
        ToolStripStatusLabel1.Text = "Font changed to Times New Roman"
    End Sub

    Private Sub BlackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BlackToolStripMenuItem.Click
        RichTextBox1.ForeColor = Color.Black
        ToolStripStatusLabel1.Text = "Text color changed to Black"
    End Sub

    Private Sub BlueToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BlueToolStripMenuItem.Click
        RichTextBox1.ForeColor = Color.Blue
        ToolStripStatusLabel1.Text = "Text color changed to Blue"
    End Sub

    Private Sub RedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RedToolStripMenuItem.Click
        RichTextBox1.ForeColor = Color.Red
        ToolStripStatusLabel1.Text = "Text color changed to Red"
    End Sub

    Private Sub WhiteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WhiteToolStripMenuItem.Click
        RichTextBox1.BackColor = Color.White
        ToolStripStatusLabel1.Text = "Background color changed to White"
    End Sub

    Private Sub LightYellowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LightYellowToolStripMenuItem.Click
        RichTextBox1.BackColor = Color.LightYellow
        ToolStripStatusLabel1.Text = "Background color changed to Light Yellow"
    End Sub

    Private Sub LightGrayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LightGrayToolStripMenuItem.Click
        RichTextBox1.BackColor = Color.LightGray
        ToolStripStatusLabel1.Text = "Background color changed to Light Gray"
    End Sub

    Private Sub DarkModeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DarkModeToolStripMenuItem.Click
        isDarkMode = DarkModeToolStripMenuItem.Checked

        If isDarkMode Then
            Me.BackColor = Color.FromArgb(30, 30, 30)
            RichTextBox1.BackColor = Color.FromArgb(45, 45, 45)
            RichTextBox1.ForeColor = Color.WhiteSmoke
            MenuStrip1.BackColor = Color.FromArgb(30, 30, 30)
            MenuStrip1.ForeColor = Color.WhiteSmoke
            StatusStrip1.BackColor = Color.FromArgb(30, 30, 30)
            StatusStrip1.ForeColor = Color.WhiteSmoke
            ToolStripStatusLabel1.Text = "Dark mode enabled"
        Else
            Me.BackColor = SystemColors.Control
            RichTextBox1.BackColor = Color.White
            RichTextBox1.ForeColor = Color.Black
            MenuStrip1.BackColor = SystemColors.Control
            MenuStrip1.ForeColor = Color.Black
            StatusStrip1.BackColor = SystemColors.Control
            StatusStrip1.ForeColor = Color.Black
            ToolStripStatusLabel1.Text = "Light mode enabled"
        End If
    End Sub

    Private Sub WordWrapToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WordWrapToolStripMenuItem.Click
        RichTextBox1.WordWrap = WordWrapToolStripMenuItem.Checked
        ToolStripStatusLabel1.Text = If(WordWrapToolStripMenuItem.Checked, "Word wrap enabled", "Word wrap disabled")
    End Sub

    Private Sub StatusBarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StatusBarToolStripMenuItem.Click
        StatusStrip1.Visible = StatusBarToolStripMenuItem.Checked
    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged
        isFileSaved = False
        UpdateTitle()
    End Sub

    Private Sub RichTextBox1_SelectionChanged(sender As Object, e As EventArgs) Handles RichTextBox1.SelectionChanged
        UpdateStatusBar()
    End Sub

    Private Sub UpdateStatusBar()
        Dim line As Integer = RichTextBox1.GetLineFromCharIndex(RichTextBox1.SelectionStart) + 1
        Dim col As Integer = RichTextBox1.SelectionStart - RichTextBox1.GetFirstCharIndexOfCurrentLine() + 1
        ToolStripStatusLabel3.Text = $"Ln {line}, Col {col}"

        Dim charCount As Integer = RichTextBox1.Text.Length
        Dim selectedCount As Integer = RichTextBox1.SelectionLength
        If selectedCount > 0 Then
            ToolStripStatusLabel2.Text = $"Characters: {charCount} | Selected: {selectedCount}"
        Else
            ToolStripStatusLabel2.Text = $"Characters: {charCount}"
        End If
    End Sub

    Private Sub UpdateTitle()
        Dim fileName As String = If(String.IsNullOrEmpty(currentFilePath), "Untitled", Path.GetFileName(currentFilePath))
        Dim modifiedIndicator As String = If(isFileSaved, "", "*")
        Me.Text = $"Text Editor - {fileName}{modifiedIndicator}"
    End Sub

    Private Function CheckSaveChanges() As Boolean
        If Not isFileSaved Then
            Dim result As DialogResult = MessageBox.Show("Do you want to save changes?", "Save Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Return SaveFile()
            ElseIf result = DialogResult.Cancel Then
                Return False
            End If
        End If
        Return True
    End Function

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not CheckSaveChanges() Then
            e.Cancel = True
        Else
            SaveRecentFiles()
        End If
    End Sub

    Private Sub AddToRecentFiles(filePath As String)
        If recentFiles.Contains(filePath) Then
            recentFiles.Remove(filePath)
        End If

        recentFiles.Insert(0, filePath)

        If recentFiles.Count > MaxRecentFiles Then
            recentFiles.RemoveAt(MaxRecentFiles)
        End If

        UpdateRecentFilesMenu()
    End Sub

    Private Sub UpdateRecentFilesMenu()
        RecentFilesToolStripMenuItem.DropDownItems.Clear()

        If recentFiles.Count = 0 Then
            Dim noItemsMenuItem As New ToolStripMenuItem("No recent files")
            noItemsMenuItem.Enabled = False
            RecentFilesToolStripMenuItem.DropDownItems.Add(noItemsMenuItem)
        Else
            For i As Integer = 0 To recentFiles.Count - 1
                Dim filePath As String = recentFiles(i)
                Dim menuItem As New ToolStripMenuItem($"{i + 1}. {Path.GetFileName(filePath)}")
                menuItem.Tag = filePath
                menuItem.ToolTipText = filePath
                AddHandler menuItem.Click, AddressOf RecentFileMenuItem_Click
                RecentFilesToolStripMenuItem.DropDownItems.Add(menuItem)
            Next

            RecentFilesToolStripMenuItem.DropDownItems.Add(New ToolStripSeparator())

            Dim clearMenuItem As New ToolStripMenuItem("Clear Recent Files")
            AddHandler clearMenuItem.Click, AddressOf ClearRecentFiles_Click
            RecentFilesToolStripMenuItem.DropDownItems.Add(clearMenuItem)
        End If
    End Sub

    Private Sub RecentFileMenuItem_Click(sender As Object, e As EventArgs)
        Dim menuItem As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)
        Dim filePath As String = menuItem.Tag.ToString()

        If File.Exists(filePath) Then
            If CheckSaveChanges() Then
                OpenFile(filePath)
            End If
        Else
            MessageBox.Show("File not found: " & filePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            recentFiles.Remove(filePath)
            UpdateRecentFilesMenu()
        End If
    End Sub

    Private Sub ClearRecentFiles_Click(sender As Object, e As EventArgs)
        recentFiles.Clear()
        UpdateRecentFilesMenu()
        ToolStripStatusLabel1.Text = "Recent files cleared"
    End Sub

    Private Sub LoadRecentFiles()
        Try
            Dim settingsPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TextEditor")
            Dim recentFilesPath As String = Path.Combine(settingsPath, "recent.txt")

            If File.Exists(recentFilesPath) Then
                recentFiles.Clear()
                Dim lines() As String = File.ReadAllLines(recentFilesPath)
                For Each line As String In lines
                    If Not String.IsNullOrWhiteSpace(line) AndAlso File.Exists(line) Then
                        recentFiles.Add(line)
                    End If
                Next
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub SaveRecentFiles()
        Try
            Dim settingsPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TextEditor")
            If Not Directory.Exists(settingsPath) Then
                Directory.CreateDirectory(settingsPath)
            End If

            Dim recentFilesPath As String = Path.Combine(settingsPath, "recent.txt")
            File.WriteAllLines(recentFilesPath, recentFiles.ToArray())
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If autoSaveEnabled AndAlso Not isFileSaved AndAlso Not String.IsNullOrEmpty(currentFilePath) Then
            SaveFileToPath(currentFilePath)
            ToolStripStatusLabel1.Text = "Auto-saved at " & DateTime.Now.ToString("HH:mm:ss")
        End If
    End Sub
End Class
