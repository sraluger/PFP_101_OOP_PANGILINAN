
Public Class Form1

    ' ==========================================
    ' MDI CHILD FORM METHOD
    ' ==========================================
    Private Sub OpenChild(child As Form)

        child.MdiParent = Me
        child.Show()
        child.BringToFront()

    End Sub


    ' ==========================================
    ' MENU CLICK EVENTS
    ' ==========================================

    Private Sub ToolStripMenu19_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem19.Click

    End Sub

    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles Week11.Click

    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        OpenChild(New Week1())
    End Sub

    Private Sub mnuClassesAndObjects_Click(sender As Object, e As EventArgs) Handles mnuClassesAndObjects.Click
        OpenChild(New Week2C())
    End Sub

    Private Sub mnuEncapsulation_Click(sender As Object, e As EventArgs) Handles mnuEncapsulation.Click
        OpenChild(New Week2E())
    End Sub

    Private Sub mnuInheritance_Click(sender As Object, e As EventArgs) Handles mnuInheritance.Click
        OpenChild(New Week2I())
    End Sub

    Private Sub mnuPolymorphism_Click(sender As Object, e As EventArgs) Handles mnuPolymorphism.Click
        OpenChild(New Week2P())
    End Sub

    Private Sub ToolStripMenuItem4_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem4.Click
        OpenChild(New Week3())
    End Sub

    Private Sub WK3A_Click(sender As Object, e As EventArgs) Handles WK3A.Click
        OpenChild(New Week3G())
    End Sub

    Private Sub WK3B_Click(sender As Object, e As EventArgs) Handles WK3B.Click
        OpenChild(New Week3P())
    End Sub

    Private Sub WK3B1_Click(sender As Object, e As EventArgs) Handles WK3B1.Click
        OpenChild(New Week3PS())
    End Sub

    Private Sub WK3C_Click(sender As Object, e As EventArgs) Handles WK3C.Click
        OpenChild(New Week3E())
    End Sub

    Private Sub WK4A_Click(sender As Object, e As EventArgs) Handles WK4A.Click
        OpenChild(New Week4V())
    End Sub

    Private Sub WK4B_Click(sender As Object, e As EventArgs) Handles WK4B.Click
        OpenChild(New Week4CP())
    End Sub

    Private Sub WK4B1_Click(sender As Object, e As EventArgs) Handles WK4B1.Click
        OpenChild(New Week4CM())
    End Sub

    Private Sub WK4B2_Click(sender As Object, e As EventArgs) Handles WK4B2.Click
        OpenChild(New Week4CE())
    End Sub

    Private Sub WK4C_Click(sender As Object, e As EventArgs) Handles WK4C.Click
        OpenChild(New Week4BC())
    End Sub

    Private Sub ToolStripMenuItem5_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem5.Click
        OpenChild(New Week4())
    End Sub

    Private Sub ToolStripMenuItem6_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem6.Click
        OpenChild(New Week5())
    End Sub

    Private Sub ToolStripMenuItem7_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem7.Click
        OpenChild(New Week6())
    End Sub

    Private Sub ToolStripMenuItem8_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem8.Click
        OpenChild(New Week7())
    End Sub

    Private Sub ToolStripMenuItem9_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem9.Click
        OpenChild(New Week8())
    End Sub

    ' WEEK 10
    Private Sub ToolStripMenuItem10_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem10.Click
        OpenChild(New Week10())
    End Sub
    Private Sub Week11Click(sender As Object, e As EventArgs) Handles Week11.Click
        OpenChild(New Week11())
    End Sub

    Private Sub Week13Click(sender As Object, e As EventArgs) Handles Week13.Click
        OpenChild(New Week13())
    End Sub

    Private Sub Week15Click(sender As Object, e As EventArgs) Handles Week15.Click
        OpenChild(New Week15())
    End Sub

    Private Sub AnimationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AnimationToolStripMenuItem.Click
        OpenChild(New frmCannibals())
    End Sub

    Private Sub mnuLessons_Click(sender As Object, e As EventArgs) Handles mnuLessons.Click

    End Sub

    Private Sub Pangilinan_Click(sender As Object, e As EventArgs) Handles Pangilinan.Click

    End Sub


    ' ==========================================
    ' FORM LOAD AND MODERN DESIGN
    ' ==========================================

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' MAIN WINDOW
        Me.BackColor = Color.FromArgb(244, 246, 250)
        Me.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Me.WindowState = FormWindowState.Maximized

        ' MDI BACKGROUND
        For Each ctrl As Control In Me.Controls

            If TypeOf ctrl Is MdiClient Then
                ctrl.BackColor = Color.FromArgb(244, 246, 250)
            End If

        Next

        ' NAVIGATION BAR
        MenuStrip1.BackColor = Color.White
        MenuStrip1.ForeColor = Color.FromArgb(23, 43, 77)
        MenuStrip1.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        MenuStrip1.Padding = New Padding(10, 6, 10, 6)
        MenuStrip1.GripStyle = ToolStripGripStyle.Hidden

        ' CUSTOM MENU COLORS
        MenuStrip1.Renderer = New ToolStripProfessionalRenderer(New MinimalMenuColors())

    End Sub

End Class


' ==========================================
' CUSTOM MENU COLOR CLASS
' ==========================================

Public Class MinimalMenuColors
    Inherits ProfessionalColorTable

    Public Overrides ReadOnly Property MenuStripGradientBegin As Color
        Get
            Return Color.White
        End Get
    End Property

    Public Overrides ReadOnly Property MenuStripGradientEnd As Color
        Get
            Return Color.White
        End Get
    End Property

    Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
        Get
            Return Color.White
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemSelected As Color
        Get
            Return Color.FromArgb(232, 240, 254)
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemSelectedGradientBegin As Color
        Get
            Return Color.FromArgb(232, 240, 254)
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemSelectedGradientEnd As Color
        Get
            Return Color.FromArgb(232, 240, 254)
        End Get
    End Property

    Public Overrides ReadOnly Property MenuItemBorder As Color
        Get
            Return Color.Transparent
        End Get
    End Property

    Public Overrides ReadOnly Property MenuBorder As Color
        Get
            Return Color.FromArgb(230, 234, 240)
        End Get
    End Property

End Class
