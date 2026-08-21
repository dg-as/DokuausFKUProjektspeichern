Imports Dapper.Contrib.Extensions

<Table("Projekte")>
Public Class FFProjekte
	<key>
	Public Property DSN as Guid
	Public Property ÄN_BEN_DSN as Guid
	Public Property NEU_BEN_DSN as Guid
	Public Property ANGELEGT as DateTime
	Public Property TOUCH as DateTime
	Public Property PROJEKTE_DSN as Guid
	Public Property NOTIZ as String
	Public Property KENNUNG as String
	Public Property BEZEICHNUNG as String
	Public Property FARCHIV as Integer
	Public Property SUCHNAME as String
	Public Property CONTROLS as String
	Public Property STATEMENT as String
	Public Property STICHWORT as String
	Public Property STICHWORT2 as String
	Public Property ACL as String
	Public Property stamp as Byte()
	Public Property EMSK_DSN as Guid
	Public Property Creator_DSN as Guid
End Class
