SELECT        Region.RegionID, Suppliers.City, Suppliers.Region
FROM            Region CROSS JOIN
                         Suppliers
                         WHERE RegionID = '2'