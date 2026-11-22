' PrecureXMLAccess.GetInstance() が参照する My.Application.Info.DirectoryPath 用の差分テスト専用シム。
' 本家はMyType=Windowsのコンパイラ自動生成コード(My.Computer/My.User等を含む)に依存しているが、
' それらはMicrosoft.VisualBasic.Forms(Windows専用)が無いと.NET 8 + macOSでは解決できない。
' ここでは使われている1プロパティ(My.Application.Info.DirectoryPath)だけを、
' 実行アセンブリの出力先ディレクトリを返す素朴な実装で代替する。
' (My.Resources は本家のResources.Designer.vbがそのままNamespace My.Resourcesを定義しているので、
'  こちらとは独立に動作する。)
Namespace My

    Friend Module MyApplicationAccessor
        Private ReadOnly _application As New MyApplicationShim

        Friend ReadOnly Property Application As MyApplicationShim
            Get
                Return _application
            End Get
        End Property
    End Module

    Friend Class MyApplicationShim
        Public ReadOnly Property Info As New MyApplicationShimInfo
    End Class

    Friend Class MyApplicationShimInfo
        Public ReadOnly Property DirectoryPath As String
            Get
                Return AppContext.BaseDirectory.TrimEnd(IO.Path.DirectorySeparatorChar)
            End Get
        End Property
    End Class

End Namespace
