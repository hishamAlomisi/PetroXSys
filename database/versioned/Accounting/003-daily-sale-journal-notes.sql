DECLARE @notesCollation sysname, @notesNullable bit;

SELECT @notesCollation = collation_name, @notesNullable = is_nullable
FROM sys.columns
WHERE object_id = OBJECT_ID(N'dbo.tblEntriesDetails', N'U')
  AND name = N'Notes'
  AND system_type_id IN (167, 231)
  AND max_length <> -1;

IF @notesCollation IS NOT NULL
BEGIN
    DECLARE @expandNotes nvarchar(500);
    SET @expandNotes = N'ALTER TABLE dbo.tblEntriesDetails ALTER COLUMN Notes nvarchar(max) COLLATE '
        + @notesCollation + CASE WHEN @notesNullable = 1 THEN N' NULL' ELSE N' NOT NULL' END;
    EXEC sys.sp_executesql @expandNotes;
END;
