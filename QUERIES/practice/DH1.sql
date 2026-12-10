SELECT        Viewing.clientID, Client.fName, Client.lName, Viewing.Comment
FROM            Client CROSS JOIN
                         PropertyForRent CROSS JOIN
                         GetPropData CROSS JOIN
                         Viewing

