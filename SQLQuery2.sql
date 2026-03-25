SELECT C.[PkID],[Contact],[JobTitle],[Status]
	,E.TimeStamp, E.Description
  FROM [JobHunt].[dbo].[Contacts] C
  LEFT OUTER JOIN [Events]  E ON C.PkID = E.ContactId
  order by C.Contact, E.TimeStamp


  delete from Events
  delete from Contacts where PkID = 6