' VB版 (ChiriNulluo.Mahjong.Precure) の PrecureHandChecker.IsCompleted / GetYakuInfo を、
' 固定の手牌パターンに対して実行し、Go版と比較できる形式で標準出力に書き出す。
' 出力は1ケース1行、パイプ区切り: CaseName|IsCompleted|YakuName:Point,...|Total|NoYaku
' Go側 (tools/difftest/go/main.go) が同じケースを同じ書式で出力するので、diff で比較する。

Imports System.Data
Imports ChiriNulluo.Mahjong.Precure.HandChecker
Imports ChiriNulluo.Mahjong.Precure.Tiles

Module Program

    Sub Main()
        Dim cases As New List(Of TestCase) From {
            New TestCase("HandA_Complete_RealYaku",
                New List(Of String) From {"0301", "0302", "0303", "0101", "0101", "0101", "0102", "0102", "0102", "0201", "0201", "0201", "0103", "0103"},
                False),
            New TestCase("HandA_Complete_RealYaku_Riichi",
                New List(Of String) From {"0301", "0302", "0303", "0101", "0101", "0101", "0102", "0102", "0102", "0201", "0201", "0201", "0103", "0103"},
                True),
            New TestCase("HandB_Incomplete_13Tiles",
                New List(Of String) From {"0301", "0302", "0303", "0101", "0101", "0101", "0102", "0102", "0102", "0201", "0201", "0201", "0103"},
                False),
            New TestCase("HandC_Scattered_NotComplete",
                New List(Of String) From {"0101", "0102", "0103", "0201", "0202", "0301", "0302", "0303", "0304", "0305", "0306", "0401", "0402"},
                False),
            New TestCase("HandD_DX_AllStars",
                New List(Of String) From {"0101", "0102", "0103", "0201", "0202", "0301", "0302", "0303", "0304", "0305", "0306", "0401", "0402", "0403"},
                False)
        }

        For Each c In cases
            RunCase(c)
        Next
    End Sub

    Private Sub RunCase(c As TestCase)
        Dim fullCounts As SortedList(Of String, Integer) = NewZeroFilledTileMap()
        For Each id In c.TileIDs
            fullCounts(id) += 1
        Next

        Dim checker As New PrecureHandChecker(fullCounts)
        Dim isCompleted As Boolean = checker.IsCompleted()

        Dim yakuPart As String = ""
        Dim total As Integer = 0
        Dim noYaku As Boolean = False

        If isCompleted Then
            Dim table = checker.GetYakuInfo(c.RiichiDone)
            Dim parts As New List(Of String)
            For Each row As DataRow In table.Rows
                parts.Add(CStr(row("YakuName")) & ":" & CStr(row("Point")))
                total += CInt(row("Point"))
            Next
            yakuPart = String.Join(",", parts)
            noYaku = checker.IsSetCompleteButNoYakus
        End If

        Console.WriteLine($"{c.Name}|{isCompleted}|{yakuPart}|{total}|{noYaku}")
    End Sub

    Private Function NewZeroFilledTileMap() As SortedList(Of String, Integer)
        Dim map As New SortedList(Of String, Integer)
        For Each id In PrecureCharacterSet.GetInstance().AllCharacterTilesIDList
            map(id) = 0
        Next
        Return map
    End Function

    Private Class TestCase
        Public Property Name As String
        Public Property TileIDs As List(Of String)
        Public Property RiichiDone As Boolean

        Public Sub New(name As String, tileIDs As List(Of String), riichiDone As Boolean)
            Me.Name = name
            Me.TileIDs = tileIDs
            Me.RiichiDone = riichiDone
        End Sub
    End Class

End Module
