# SuPapers - msht

## credentials
  usr msht_SupapersDefaultUser
  pwd SupapersPwd_siliconpower#2733@1975

## Sefahan Univ
###  Windows Server 2019
  IP : 185.186.242.236:3389
  usr: administrator
  pdw: AdminResearch@3831

### SQLServer (SQLExpress) :
  pwd _MajidShTehrani@1975

### Windows Admin Center:
  usr: Administrator
  pdw: AdminResearch@3831





## Tables
### Accounts
AccountId
AuthorId
UserName
Password
AccountTags
  1:Active 2:Admin

### Authors
AuthorId
DepartmentId
AuthorNameEn
AuthorNameFa
NationalId
Mobile
Email
AuthorTags
  1:approvedAuthor 2:starredAuthor 4:blackListed
+List<Paper> Papers

### Countries
CountryId
CountryEn

### Departments
DepartmentId
DepartmentFa

### Journals
JournalId
JournalEn
JournalFa

### Logx
LogDateTime
LogString

### PaperAuthors
PaperAuthorId
PaperId
AuthorId
ZOrder
PercentShare
PaperAuthorTags
  1:student? 2:affiliated? 4:corresponding? 8:recordCreator?

### PaperFields
PaperFieldId
PaperFieldEn
PaperFieldFa

### Papers
PaperId
PaperTypeId
PaperFieldId
PaperLang
YearEn
YearFa
PaperTitleEn
PaperTitleFa
Publisher
Detail
DOI
URLx
PaperNotes
PaperTags
  bit1:approved? bit2:with Author?   
+List<Author> Authors

### PaperTypes
PaperTypeId
PaperTypeFa
PaperTypeCat 
  1:Conference 2:Journal 3:Book



# Methods
## Read_Papers()
  modes:
  withAuthor
  withAdmin
  withAdminByAuthorId
  withAdminByPaperType
  withAdminByPaperField
  approvedPapersByAuthorId
  approvedPapersByPaperType
  approvedPapersByPaperField



# stored procedures
## sp_ReadPapers
modes:
  onePaper
  withAuthors
  withAuthor
  withAdmin
  withAdminByAuthorId
  withAdminByPaperTypeId
  withAdminByPaperFieldId
  withAdminByDepartmentId
  approved
  approvedByAuthorId
  approvedByPaperTypeId
  approvedByPaperFieldId
  approvedByDepartmentId

## sp_ReadAuthors
modes:
  oneAuthor
  byPaperId
  approved
  starred
  blacList
  student
  affiliated
  corresponding
  byDepartmentId
  byPaperTypeId
  byPaperFieldId

## other stored procedures
sp_Login

sp_Create_Author
sp_Create_Paper
sp_Create_PaperAuthor

sp_Read_PapersByYear
sp_Read_PapersByAuthorKeyword

sp_Read_AuthorsByKeyword
sp_Read_AuthorsByYear
sp_Read_Departments
sp_Read_PaperFields
sp_Read_PaperTypes
