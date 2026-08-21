
Imports Dapper.Contrib.Extensions

<Table("BLOB")>
Public Class FFBlob
	<key>
    Public Property DSN as Guid
	Public Property strSourceFilename as String
	Public Property lngSize as Integer
	Public Property lngTyp as Integer
	Public Property strFulltext as String
	Public Property strLinkTable as String
	Public Property uidLINK_DSN as Guid
	Public Property CHECKOUT_BEN_DSN as Guid
	Public Property dtmFileDate as DateTime
	Public Property Blob as Byte()
	Public Property CID as String
	Public Property stamp as Byte()
	Public Property remoteLocation as String
	Public Property hash as String

End Class
