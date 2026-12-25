Imports ChiriNulluo.Mahjong.Core.Tiles

' 差分テスト専用の PrecureCharacterSet。
' 本家 ChiriNulluo.Mahjong.Precure/Tiles/PrecureCharacterSet.vb と全く同じ内容だが、
' コンストラクタの牌アイコン（System.Drawing.Bitmap）読み込みループだけを取り除いている。
' 理由: System.Drawing.Common は .NET 7 以降 Windows 以外では PlatformNotSupportedException を
' 無条件に投げるため、macOS/.NET 8 ではこのループを実行した時点でテストが実行不能になる。
' IsCompleted / GetYakuInfo は TileImages を参照しないため、取り除いても判定結果に影響しない。
Namespace Tiles

    Public NotInheritable Class PrecureCharacterSet
        Implements TileSet(Of PreCureCharacterTile)

        Private Shared _instance As PrecureCharacterSet

        Public Shared Function GetInstance() As PrecureCharacterSet
            If _instance Is Nothing Then
                _instance = New PrecureCharacterSet
            End If
            Return _instance
        End Function

        Private Sub New()
            Dim _dataAccess As DataAccess.PrecureXMLAccess = DataAccess.PrecureXMLAccess.GetInstance()

            _regularPrecureTilesList = _dataAccess.GetRegularPrecureDataFromXML(Nothing, Nothing, Nothing, Nothing)
            _specialCharacterTilesList = _dataAccess.GetSpecialCharacterDataFromXML(Nothing, Nothing, Nothing, Nothing)

            Me._allCharacterTilesList = _dataAccess.GetCharacterDataFromXML(Nothing, Nothing, Nothing, Nothing, True)

            ' [差分テスト用に省略] 牌アイコン(Bitmap)読み込みループ。IsCompleted/GetYakuInfoは使用しない。

            _tileSuitsCount = _dataAccess.GetTileSuitsCount()

        End Sub

        Public Function InitializeTileListForNewRound(Optional revealedTiles As List(Of String) = Nothing,
                                                      Optional unrevealedTiles As List(Of String) = Nothing) As List(Of PreCureCharacterTile)
            Dim _dataAccess As DataAccess.PrecureXMLAccess = DataAccess.PrecureXMLAccess.GetInstance()

            Me._currentRoundTotalTilesList = New List(Of PreCureCharacterTile)
            Me._currentRoundRevealedBonusTilesList = New List(Of PreCureCharacterTile)
            Me._currentRoundUnrevealedBonusTilesList = New List(Of PreCureCharacterTile)

            _dataAccess.FillRegularPrecureDataFromXML(Me._currentRoundTotalTilesList, Nothing, Nothing, Nothing, Nothing)
            _dataAccess.FillRegularPrecureDataFromXML(Me._currentRoundTotalTilesList, Nothing, Nothing, Nothing, Nothing)
            _dataAccess.FillRegularPrecureDataFromXML(Me._currentRoundTotalTilesList, Nothing, Nothing, Nothing, Nothing)
            _dataAccess.FillRegularPrecureDataFromXML(Me._currentRoundTotalTilesList, Nothing, Nothing, Nothing, Nothing)

            Me._sortedCurrentRoundDistinctTotalIDSet.Clear()
            _dataAccess.GetRegularPrecureDataFromXML(Nothing, Nothing, Nothing, Nothing).Select(Of String)(Function(x) x.ID).Distinct.ToList.ForEach(Sub(y) Me._sortedCurrentRoundDistinctTotalIDSet.Add(y))

            Me.AddBonusTiles(revealedTiles, True)
            Me.AddBonusTiles(unrevealedTiles, False)

            Return Me._currentRoundTotalTilesList
        End Function

#Region "Property"

        Private _sortedCurrentRoundDistinctTotalIDSet As New SortedSet(Of String)
        Public ReadOnly Property SortedCurrentRoundDistinctTotalIDSet As SortedSet(Of String)
            Get
                Return _sortedCurrentRoundDistinctTotalIDSet
            End Get
        End Property

        Private _currentRoundTotalTilesList As List(Of PreCureCharacterTile)
        Public ReadOnly Property CurrentRoundTotalTilesList As List(Of PreCureCharacterTile) Implements TileSet(Of PreCureCharacterTile).CurrentRoundTotalTilesList
            Get
                Return _currentRoundTotalTilesList
            End Get
        End Property

        Public ReadOnly Property CurrentRoundTotalTilesIDList As List(Of String) Implements TileSet(Of PreCureCharacterTile).CurrentRoundTotalTilesIDList
            Get
                Return _currentRoundTotalTilesList.Select(Function(x) x.ID).ToList
            End Get
        End Property

        Private _currentRoundRevealedBonusTilesList As List(Of PreCureCharacterTile)
        Public ReadOnly Property CurrentRoundRevealedBonusTilesList As List(Of PreCureCharacterTile)
            Get
                Return _currentRoundRevealedBonusTilesList
            End Get
        End Property

        Public ReadOnly Property CurrentRoundRevealedBonusTilesIDList As List(Of String)
            Get
                Return _currentRoundRevealedBonusTilesList.Select(Function(x) x.ID).ToList
            End Get
        End Property

        Private _currentRoundUnrevealedBonusTilesList As List(Of PreCureCharacterTile)
        Public ReadOnly Property CurrentRoundUnrevealedBonusTilesList As List(Of PreCureCharacterTile)
            Get
                Return _currentRoundUnrevealedBonusTilesList
            End Get
        End Property

        Public ReadOnly Property CurrentRoundUnrevealedBonusTilesIDList As List(Of String)
            Get
                Return _currentRoundUnrevealedBonusTilesList.Select(Function(x) x.ID).ToList
            End Get
        End Property

        Private _allCharacterTilesList As List(Of PreCureCharacterTile)
        Public ReadOnly Property AllCharacterTilesList As List(Of PreCureCharacterTile)
            Get
                Return _allCharacterTilesList
            End Get
        End Property

        Public ReadOnly Property AllCharacterTilesIDList As List(Of String)
            Get
                Return _allCharacterTilesList.Select(Function(x) x.ID).ToList
            End Get
        End Property

        Private _regularPrecureTilesList As List(Of PreCureCharacterTile)
        Public ReadOnly Property RegularPrecureTilesList As List(Of PreCureCharacterTile)
            Get
                Return _regularPrecureTilesList
            End Get
        End Property

        Public ReadOnly Property RegularPrecureTilesIDList As List(Of String)
            Get
                Return _regularPrecureTilesList.Select(Function(x) x.ID).ToList
            End Get
        End Property

        Private _specialCharacterTilesList As List(Of PreCureCharacterTile)
        Public ReadOnly Property SpecialCharacterTilesList As List(Of PreCureCharacterTile)
            Get
                Return _specialCharacterTilesList
            End Get
        End Property

        Public ReadOnly Property SpecialTilesIDList As List(Of String)
            Get
                Return _specialCharacterTilesList.Select(Function(x) x.ID).ToList
            End Get
        End Property

        Private _tileSuitsCount As Integer
        Public ReadOnly Property TileSuitsCount As Integer
            Get
                Return _tileSuitsCount
            End Get
        End Property

        ' [差分テスト用に省略] TileImages (System.Drawing.Bitmap の辞書)。IsCompleted/GetYakuInfoは使用しない。

#End Region

        Private Sub AddBonusTiles(tiles As List(Of String), isRevealedTiles As Boolean)
            Dim _random As New System.Random()

            Dim _maxTiles As Integer
            Dim _currentRoundSpecialTilesList As List(Of PreCureCharacterTile)

            If isRevealedTiles Then
                _maxTiles = Constants.Constants.RevealedBonusTileNumber
                _currentRoundSpecialTilesList = _currentRoundRevealedBonusTilesList
            Else
                _maxTiles = Constants.Constants.UnrevealedBonusTileNumber
                _currentRoundSpecialTilesList = _currentRoundUnrevealedBonusTilesList
            End If

            Dim i As Integer = 0
            While i < _maxTiles
                Dim _item As PreCureCharacterTile

                If tiles Is Nothing Then
                    Dim _index = _random.Next(_specialCharacterTilesList.Count)
                    _item = _specialCharacterTilesList(_index)
                Else
                    _item = Me.GetTileDefinition(tiles(i))
                End If

                If Not Me.CurrentRoundTotalTilesIDList.Contains(_item.ID) Then

                    i += 1
                    Dim _item0 = New PreCureCharacterTile(_item.ID, _item.Name, _item.CureName, True)
                    Dim _item1 = New PreCureCharacterTile(_item.ID, _item.Name, _item.CureName, True)
                    Dim _item2 = New PreCureCharacterTile(_item.ID, _item.Name, _item.CureName, True)
                    Dim _item3 = New PreCureCharacterTile(_item.ID, _item.Name, _item.CureName, True)

                    With _currentRoundTotalTilesList
                        .Add(_item0)
                        .Add(_item1)
                        .Add(_item2)
                        .Add(_item3)
                    End With

                    With _currentRoundSpecialTilesList
                        .Add(_item0)
                        .Add(_item1)
                        .Add(_item2)
                        .Add(_item3)
                    End With

                    Me._sortedCurrentRoundDistinctTotalIDSet.Add(_item.ID)
                End If

            End While
        End Sub

        Public Function GetTileDefinition(id As String) As PreCureCharacterTile
            Dim _dataAccess As DataAccess.PrecureXMLAccess = DataAccess.PrecureXMLAccess.GetInstance()
            Dim _precures As List(Of PreCureCharacterTile) = _dataAccess.GetCharacterDataFromXML(Left(id, 2), Right(id, 2), Nothing, Nothing, True)

            If _precures.Count > 0 Then
                Return _precures(0)
            Else
                Return Nothing
            End If

        End Function

    End Class

End Namespace
