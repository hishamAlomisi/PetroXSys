SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblStation_BranchMaterialTransfers',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblStation_BranchMaterialTransfers
    (
        ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblStation_BranchMaterialTransfers PRIMARY KEY,
        DocumentNumber bigint NULL,
        DocumentDate datetime2(3) NOT NULL,
        MaterialID bigint NOT NULL,
        Quantity decimal(28,9) NOT NULL,
        UnitCost decimal(28,9) NOT NULL,
        SourceBranchID bigint NOT NULL,
        DestinationBranchID bigint NOT NULL,
        SourceStorageID bigint NOT NULL,
        DestinationStorageID bigint NOT NULL,
        SourceTankID bigint NOT NULL,
        DestinationTankID bigint NOT NULL,
        DriverName nvarchar(150) NULL,
        DriverPhone nvarchar(40) NULL,
        TruckNumber nvarchar(60) NULL,
        Notes nvarchar(1000) NULL,
        PumpID bigint NULL,
        WorkerID bigint NULL,
        IssueEntryID bigint NULL,
        SupplyEntryID bigint NULL,
        OperationID uniqueidentifier NOT NULL,
        UserID bigint NOT NULL,
        Prints bigint NOT NULL CONSTRAINT DF_BranchMaterialTransfer_Prints DEFAULT(0),
        CreatedAt datetime2(3) NOT NULL CONSTRAINT DF_BranchMaterialTransfer_CreatedAt DEFAULT(SYSDATETIME()),
        EnterTime varchar(50) NULL,
        TheYear int NOT NULL CONSTRAINT DF_BranchMaterialTransfer_Year DEFAULT(YEAR(SYSDATETIME())),
        BranchID bigint NOT NULL,
        Version rowversion NOT NULL,
        CONSTRAINT FK_BranchMaterialTransfer_Owner FOREIGN KEY(BranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT FK_BranchMaterialTransfer_SourceBranch FOREIGN KEY(SourceBranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT FK_BranchMaterialTransfer_DestinationBranch FOREIGN KEY(DestinationBranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT FK_BranchMaterialTransfer_Material FOREIGN KEY(MaterialID) REFERENCES dbo.tblMaterials(id),
        CONSTRAINT FK_BranchMaterialTransfer_SourceStorage FOREIGN KEY(SourceStorageID) REFERENCES dbo.tblAccounts(ID),
        CONSTRAINT FK_BranchMaterialTransfer_DestinationStorage FOREIGN KEY(DestinationStorageID) REFERENCES dbo.tblAccounts(ID),
        CONSTRAINT FK_BranchMaterialTransfer_SourceTank FOREIGN KEY(SourceTankID,MaterialID) REFERENCES dbo.tblStation_Tanks(id,materialID),
        CONSTRAINT FK_BranchMaterialTransfer_DestinationTank FOREIGN KEY(DestinationTankID,MaterialID) REFERENCES dbo.tblStation_Tanks(id,materialID),
        CONSTRAINT FK_BranchMaterialTransfer_SourcePump FOREIGN KEY(PumpID) REFERENCES dbo.tblPumps(id),
        CONSTRAINT FK_BranchMaterialTransfer_SourceWorker FOREIGN KEY(WorkerID) REFERENCES dbo.tblWorkers(id),
        CONSTRAINT FK_BranchMaterialTransfer_IssueEntry FOREIGN KEY(IssueEntryID) REFERENCES dbo.tblEntries(ID),
        CONSTRAINT FK_BranchMaterialTransfer_SupplyEntry FOREIGN KEY(SupplyEntryID) REFERENCES dbo.tblEntries(ID),
        CONSTRAINT CK_BranchMaterialTransfer_Branches CHECK(BranchID>1 AND SourceBranchID>1 AND DestinationBranchID>1
            AND SourceBranchID<>DestinationBranchID AND BranchID IN(SourceBranchID,DestinationBranchID)),
        CONSTRAINT CK_BranchMaterialTransfer_Quantity CHECK(Quantity>0 AND UnitCost>=0),
        CONSTRAINT CK_BranchMaterialTransfer_Entries CHECK(IssueEntryID IS NULL OR SupplyEntryID IS NULL OR IssueEntryID<>SupplyEntryID),
        CONSTRAINT CK_BranchMaterialTransfer_Pump CHECK((PumpID IS NULL AND WorkerID IS NULL) OR (PumpID IS NOT NULL AND WorkerID IS NOT NULL))
    );

    CREATE UNIQUE INDEX UX_BranchMaterialTransfer_Operation ON dbo.tblStation_BranchMaterialTransfers(OperationID);
    CREATE UNIQUE INDEX UX_BranchMaterialTransfer_IssueEntry ON dbo.tblStation_BranchMaterialTransfers(IssueEntryID) WHERE IssueEntryID IS NOT NULL;
    CREATE UNIQUE INDEX UX_BranchMaterialTransfer_SupplyEntry ON dbo.tblStation_BranchMaterialTransfers(SupplyEntryID) WHERE SupplyEntryID IS NOT NULL;
    CREATE INDEX IX_BranchMaterialTransfer_Owner ON dbo.tblStation_BranchMaterialTransfers(BranchID,ID DESC);
    CREATE INDEX IX_BranchMaterialTransfer_Branches ON dbo.tblStation_BranchMaterialTransfers(SourceBranchID,DestinationBranchID,DocumentDate DESC,ID DESC)
        INCLUDE(MaterialID,Quantity,IssueEntryID,SupplyEntryID);
END;
GO

IF OBJECT_ID(N'dbo.tblStation_BranchMaterialPumpReadings',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblStation_BranchMaterialPumpReadings
    (
        ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblStation_BranchMaterialPumpReadings PRIMARY KEY,
        TransferID bigint NOT NULL,
        EntryID bigint NOT NULL,
        PumpID bigint NOT NULL,
        MaterialID bigint NOT NULL,
        WorkerID bigint NOT NULL,
        PreviousRead decimal(18,3) NOT NULL,
        CurrentRead decimal(18,3) NOT NULL,
        BranchID bigint NOT NULL,
        CreatedAt datetime2(3) NOT NULL CONSTRAINT DF_BranchMaterialPumpReadings_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT UQ_BranchMaterialPumpReading_Transfer UNIQUE(TransferID),
        CONSTRAINT FK_BranchMaterialPumpReading_Transfer FOREIGN KEY(TransferID) REFERENCES dbo.tblStation_BranchMaterialTransfers(ID),
        CONSTRAINT FK_BranchMaterialPumpReading_Entry FOREIGN KEY(EntryID) REFERENCES dbo.tblEntries(ID),
        CONSTRAINT FK_BranchMaterialPumpReading_Pump FOREIGN KEY(PumpID) REFERENCES dbo.tblPumps(id),
        CONSTRAINT FK_BranchMaterialPumpReading_Material FOREIGN KEY(MaterialID) REFERENCES dbo.tblMaterials(id),
        CONSTRAINT FK_BranchMaterialPumpReading_Worker FOREIGN KEY(WorkerID) REFERENCES dbo.tblWorkers(id),
        CONSTRAINT FK_BranchMaterialPumpReading_Branch FOREIGN KEY(BranchID) REFERENCES dbo.tblBranches(ID),
        CONSTRAINT CK_BranchMaterialPumpReading_Reads CHECK(PreviousRead>=0 AND CurrentRead>PreviousRead)
    );
    CREATE INDEX IX_BranchMaterialPumpReading_PumpHistory ON dbo.tblStation_BranchMaterialPumpReadings(PumpID,MaterialID,EntryID,ID)
        INCLUDE(PreviousRead,CurrentRead,BranchID,TransferID,WorkerID);
END;
GO

IF OBJECT_ID(N'dbo.TR_tblStation_BranchMaterialPumpReadings_RecordBranch',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_tblStation_BranchMaterialPumpReadings_RecordBranch ON dbo.tblStation_BranchMaterialPumpReadings AFTER INSERT,UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER dbo.TR_tblStation_BranchMaterialPumpReadings_RecordBranch ON dbo.tblStation_BranchMaterialPumpReadings AFTER INSERT,UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @context varbinary(128)=CONTEXT_INFO();
    DECLARE @branch bigint=CASE WHEN DATALENGTH(@context)>=12 AND SUBSTRING(@context,1,4)=0x50545842
        THEN CONVERT(bigint,SUBSTRING(@context,5,8)) END;
    IF @branch IS NULL RETURN;
    IF @branch=1 OR EXISTS(SELECT 1 FROM deleted d WHERE NOT EXISTS(
            SELECT 1 FROM dbo.tblStation_BranchMaterialTransfers t WHERE t.ID=d.TransferID AND t.BranchID=@branch
              AND t.SourceBranchID=d.BranchID
              AND ((d.BranchID=@branch AND t.PumpID IS NOT NULL AND d.EntryID=t.IssueEntryID AND d.PumpID=t.PumpID
                    AND d.WorkerID=t.WorkerID AND d.MaterialID=t.MaterialID)
                   OR (DATALENGTH(@context)>=24 AND SUBSTRING(@context,13,4)=0x42584D54
                       AND CONVERT(bigint,SUBSTRING(@context,17,8))=t.ID))))
       OR EXISTS(SELECT 1 FROM inserted i WHERE NOT EXISTS(
            SELECT 1 FROM dbo.tblStation_BranchMaterialTransfers t WHERE t.ID=i.TransferID AND t.BranchID=@branch
              AND t.SourceBranchID=i.BranchID AND t.PumpID IS NOT NULL AND i.EntryID=t.IssueEntryID
              AND i.PumpID=t.PumpID AND i.WorkerID=t.WorkerID AND i.MaterialID=t.MaterialID
              AND (i.BranchID=@branch OR (DATALENGTH(@context)>=24 AND SUBSTRING(@context,13,4)=0x42584D54
                  AND CONVERT(bigint,SUBSTRING(@context,17,8))=t.ID))))
       OR EXISTS(SELECT 1 FROM inserted i JOIN dbo.tblStation_BranchMaterialTransfers t ON t.ID=i.TransferID
                 WHERE i.BranchID<>t.SourceBranchID OR t.PumpID IS NULL OR i.PumpID<>t.PumpID
                   OR i.WorkerID<>t.WorkerID OR i.MaterialID<>t.MaterialID OR i.EntryID<>t.IssueEntryID)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن تعديل سجل قراءة مضخة التحويل خارج الفرع الذي تملك فيه المضخة.',16,73);
        RETURN;
    END;
END;
GO

IF OBJECT_ID(N'dbo.TR_tblStation_BranchMaterialTransfers_RecordBranch',N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_tblStation_BranchMaterialTransfers_RecordBranch ON dbo.tblStation_BranchMaterialTransfers AFTER INSERT,UPDATE,DELETE AS RETURN;');
GO
ALTER TRIGGER dbo.TR_tblStation_BranchMaterialTransfers_RecordBranch ON dbo.tblStation_BranchMaterialTransfers AFTER INSERT,UPDATE,DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @context varbinary(128)=CONTEXT_INFO();
    DECLARE @branch bigint=CASE WHEN DATALENGTH(@context)>=12 AND SUBSTRING(@context,1,4)=0x50545842
        THEN CONVERT(bigint,SUBSTRING(@context,5,8)) END;
    IF @branch IS NULL RETURN;
    IF @branch=1 OR EXISTS(SELECT 1 FROM deleted WHERE BranchID<>@branch OR BranchID IS NULL)
       OR EXISTS(SELECT 1 FROM inserted WHERE BranchID<>@branch OR BranchID IS NULL)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'لا يمكن إضافة أو تعديل أو حذف تحويل كميات بين الفروع خارج الفرع الذي سجله.',16,73);
        RETURN;
    END;
    IF NOT EXISTS(SELECT 1 FROM inserted)
       AND EXISTS(SELECT 1 FROM deleted d JOIN dbo.tblEntries e ON e.ID=d.IssueEntryID OR e.ID=d.SupplyEntryID)
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'احذف مستندي الصرف والتوريد وتفاصيلهما ضمن عملية التحويل أولاً.',16,73);
    END;
END;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID(N'dbo.vewStation_BranchMaterialTransfers',N'V') IS NULL
    EXEC(N'CREATE VIEW dbo.vewStation_BranchMaterialTransfers AS SELECT CONVERT(bigint,NULL) AS [الرقم] WHERE 1=0;');
GO
ALTER VIEW dbo.vewStation_BranchMaterialTransfers
AS
SELECT t.ID AS ID,t.ID AS [الرقم],t.DocumentNumber AS [رقم المستند],t.DocumentDate AS [التاريخ],
    t.BranchID AS OwnerBranchID,COALESCE(NULLIF(ob.BranchNameArabic,N''),ob.BranchNameEnglish) AS [اسم فرع الإدخال],
    t.MaterialID,m.materialName AS [المادة],t.Quantity AS [الكمية],t.UnitCost AS [سعر التكلفة],
    t.SourceBranchID,t.DestinationBranchID,
    COALESCE(NULLIF(sb.BranchNameArabic,N''),sb.BranchNameEnglish) AS [الفرع المصدر],
    COALESCE(NULLIF(db.BranchNameArabic,N''),db.BranchNameEnglish) AS [الفرع الهدف],
    t.SourceStorageID,sa.AccountName AS [المخزون المصدر],t.DestinationStorageID,da.AccountName AS [المخزون الهدف],
    t.SourceTankID,st.tankName AS [خزان المصدر],t.DestinationTankID,dt.tankName AS [خزان الهدف],
    t.DriverName AS [اسم السائق],t.DriverPhone AS [هاتف السائق],t.TruckNumber AS [رقم الشاحنة],t.Notes AS [ملاحظات],
    t.PumpID,p.pumpName AS [المضخة],t.WorkerID,w.workerName AS [العامل],
    t.IssueEntryID,t.SupplyEntryID,t.OperationID,t.UserID,u.UserName AS [المستخدم],t.CreatedAt,t.EnterTime,t.TheYear,t.BranchID,t.Version,
    CONVERT(bit,CASE WHEN t.BranchID=currentBranch.ID THEN 1 ELSE 0 END) AS CanEdit,
    CONVERT(bit,CASE WHEN t.SourceBranchID=currentBranch.ID THEN 1 ELSE 0 END) AS IsIssueForCurrentBranch,
    CONVERT(bit,CASE WHEN t.DestinationBranchID=currentBranch.ID THEN 1 ELSE 0 END) AS IsSupplyForCurrentBranch
FROM dbo.tblStation_BranchMaterialTransfers t
JOIN dbo.tblMaterials m ON m.id=t.MaterialID
JOIN dbo.tblBranches sb ON sb.ID=t.SourceBranchID
JOIN dbo.tblBranches db ON db.ID=t.DestinationBranchID
JOIN dbo.tblBranches ob ON ob.ID=t.BranchID
JOIN dbo.tblAccounts sa ON sa.ID=t.SourceStorageID
JOIN dbo.tblAccounts da ON da.ID=t.DestinationStorageID
JOIN dbo.tblStation_Tanks st ON st.id=t.SourceTankID
JOIN dbo.tblStation_Tanks dt ON dt.id=t.DestinationTankID
LEFT JOIN dbo.tblPumps p ON p.id=t.PumpID
LEFT JOIN dbo.tblWorkers w ON w.id=t.WorkerID
LEFT JOIN dbo.tblUsers u ON u.ID=t.UserID
CROSS APPLY(SELECT CONVERT(bigint,CASE WHEN DATALENGTH(CONTEXT_INFO())>=12 AND SUBSTRING(CONTEXT_INFO(),1,4)=0x50545842
    THEN SUBSTRING(CONTEXT_INFO(),5,8) ELSE 0x0000000000000000 END) AS ID) currentBranch
WHERE currentBranch.ID=1 OR t.SourceBranchID=currentBranch.ID OR t.DestinationBranchID=currentBranch.ID;
GO

IF OBJECT_ID(N'dbo.tblPermissions',N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblRols',N'U') IS NOT NULL
BEGIN
    DECLARE @items TABLE(FormName nvarchar(100),ControlName nvarchar(100),Caption nvarchar(100),SourceForm nvarchar(100),SourceName nvarchar(100),ActionNumber varchar(1));
    INSERT @items VALUES
        (N'frm_container',N'branchMaterialIssueToolStripMenuItem',N'صرف كميات بين الفروع',N'frm_container',N'tankTransferToolStripMenuItem','6'),
        (N'frm_container',N'branchMaterialReceiptToolStripMenuItem',N'توريد كميات بين الفروع',N'frm_container',N'tankTransferToolStripMenuItem','6'),
        (N'frmStationMaterialIssue',N'btnAdd',N'إضافة',N'frmBranchJournal',N'btnAdd','4'),
        (N'frmStationMaterialIssue',N'btnEdit',N'تعديل',N'frmBranchJournal',N'btnEdit','3'),
        (N'frmStationMaterialIssue',N'btnDelete',N'حذف',N'frmBranchJournal',N'btnDelete','2'),
        (N'frmStationMaterialIssue',N'buttonX1',N'طباعة',N'frmBranchJournal',N'buttonX1','5'),
        (N'frmStationMaterialIssue',N'btnSearch',N'بحث',N'frmBranchJournal',N'btnSearch','6'),
        (N'frmStationMaterialIssue',N'btnRefersh',N'تحديث',N'frmBranchJournal',N'btnRefersh','6'),
        (N'frmStationMaterialIssue',N'btnClose',N'خروج',N'frmBranchJournal',N'btnClose','6'),
        (N'frmStationMaterialReceipt',N'btnAdd',N'إضافة',N'frmBranchJournal',N'btnAdd','4'),
        (N'frmStationMaterialReceipt',N'btnEdit',N'تعديل',N'frmBranchJournal',N'btnEdit','3'),
        (N'frmStationMaterialReceipt',N'btnDelete',N'حذف',N'frmBranchJournal',N'btnDelete','2'),
        (N'frmStationMaterialReceipt',N'buttonX1',N'طباعة',N'frmBranchJournal',N'buttonX1','5'),
        (N'frmStationMaterialReceipt',N'btnSearch',N'بحث',N'frmBranchJournal',N'btnSearch','6'),
        (N'frmStationMaterialReceipt',N'btnRefersh',N'تحديث',N'frmBranchJournal',N'btnRefersh','6'),
        (N'frmStationMaterialReceipt',N'btnClose',N'خروج',N'frmBranchJournal',N'btnClose','6');

    INSERT dbo.tblPermissions(ObjectName,TheValues,objectArabic,valueArabic,thecode,images)
    SELECT i.FormName,i.ControlName,CASE WHEN i.FormName=N'frm_container' THEN N'الصفحة الرئيسية' ELSE i.Caption END,
        i.Caption,CASE WHEN i.FormName=N'frm_container' THEN N'System.Windows.Forms.ToolStripMenuItem' ELSE N'System.Windows.Forms.Control' END,i.ActionNumber
    FROM @items i WHERE NOT EXISTS(SELECT 1 FROM dbo.tblPermissions p WHERE p.ObjectName=i.FormName AND p.TheValues=i.ControlName);

    INSERT dbo.tblRols(PermissionID,GroupID,RolStatu)
    SELECT p.ID,r.GroupID,MIN(CONVERT(int,r.RolStatu))
    FROM @items i JOIN dbo.tblPermissions p ON p.ObjectName=i.FormName AND p.TheValues=i.ControlName
    JOIN dbo.tblPermissions source ON source.ObjectName=i.SourceForm AND source.TheValues=i.SourceName
    JOIN dbo.tblRols r ON r.PermissionID=source.ID
    WHERE NOT EXISTS(SELECT 1 FROM dbo.tblRols existing WHERE existing.PermissionID=p.ID AND existing.GroupID=r.GroupID)
    GROUP BY p.ID,r.GroupID;
END;
