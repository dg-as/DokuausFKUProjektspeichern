Imports Dapper.Contrib.Extensions

<Table("AKT")>
Public Class FFAkt
	<key>
	Public Property DSN as Guid
	Public Property KENNUNG as String
	Public Property AD_DSN as Guid?
	Public Property AD_B_DSN as Guid
	Public Property OBJ_DSN as Guid
	Public Property Verträge_DSN as Guid
	Public Property AKTEN_DSN as Guid
	Public Property DETAILS_DSN as Guid
	Public Property ANF_DSN as Guid
	Public Property PROJEKTE_DSN as Guid
	Public Property DATUM as DateTime
	Public Property DATUM_BIS as DateTime
	Public Property ÄN_BEN_DSN as Guid
	Public Property NEU_BEN_DSN as Guid
	Public Property VORLAGE as DateTime
	Public Property FARCHIV as Integer
	Public Property ANGELEGT as DateTime
	Public Property PRIORITÄT as Integer
	Public Property TOUCH as DateTime
	Public Property PERIODENART as Integer
	Public Property PERIODENINTERVALL as Integer
	Public Property DATEI as String
	Public Property DATEI_XLS as String
	Public Property BETRAG as Single
	Public Property KM as Single
	Public Property ABLAGE_DSN as Guid
	Public Property NW_STATUS as Integer
	Public Property ART_DSN as Guid
	Public Property BEWERTUNG as Integer
	Public Property PREIS as String
	Public Property NOTIZ as String
	Public Property ALARM as DateTime
	Public Property SUCHNAME as String
	Public Property CONTROLS as String
	Public Property STATEMENT as String
	Public Property STICHWORT1 as String
	Public Property STICHWORT2 as String
	Public Property OLECLASS as String
	Public Property LOESCHDATUM as DateTime
	Public Property ACL as String
	Public Property mailto as String
	Public Property cc as String
	Public Property bcc as String
	Public Property deferred_delivery_time as DateTime
	Public Property subject as String
	Public Property header as String
	Public Property mailfrom as String
	Public Property delivery_state as Integer
	Public Property AKT_DSN as Guid
	Public Property message_id as String
	Public Property stamp as Byte()
	Public Property from_ben_dsn as Guid
	Public Property EMSK_DSN as Guid
	Public Property ORT as String
	Public Property retryCount as Integer
	Public Property Abteilung as Integer
	Public Property Creator_DSN as Guid
	Public Property MailReplyTo as String
End Class
