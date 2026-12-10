SELECT        Staff.staffNo, Branch.branchNo, Staff.fName, Staff.lName, GetPropData.propertyNo
FROM            Branch CROSS JOIN
                         Staff CROSS JOIN
                         GetPropData