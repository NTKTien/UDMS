-- ==============================================
-- YÊU CẦU 3 - GHI NHẬT KÝ HỆ THỐNG (AUDIT)
-- ==============================================
--PHẢI ĐĂNG NHẬP ở ROOT CONTAINER (CDB$ROOT)
ALTER SESSION SET CONTAINER = CDB$ROOT;

-- 1. Kích hoạt ghi nhật ký chuẩn (Standard Audit)
ALTER SYSTEM SET AUDIT_TRAIL = DB SCOPE = SPFILE;
SHUTDOWN IMMEDIATE;
STARTUP;

-- 2. Chuyển về PDB và schema
ALTER SESSION SET CONTAINER = PDBQLDLNB;
ALTER SESSION SET CURRENT_SCHEMA = ADMIN;

-- ==============================================
-- Câu 2: Standard Audit (truy vết thao tác của user)
-- ==============================================
AUDIT SELECT, INSERT, UPDATE, DELETE ON ADMIN.NHANVIEN BY ACCESS;
AUDIT SELECT, INSERT, UPDATE, DELETE ON ADMIN.SINHVIEN BY ACCESS;
AUDIT SELECT, INSERT, UPDATE, DELETE ON ADMIN.DANGKY BY ACCESS;

AUDIT SELECT ON ADMIN.v_nhanvien_trgđv BY ACCESS;
AUDIT SELECT ON ADMIN.v_momon_gv BY ACCESS;
AUDIT SELECT ON ADMIN.v_momon_pdt BY ACCESS;
AUDIT SELECT ON ADMIN.v_momon_trgdv BY ACCESS;
AUDIT SELECT ON ADMIN.v_momon_sv BY ACCESS;

-- Procedure
AUDIT EXECUTE ON ADMIN.P_VIEW_SCORE_STUDENT_OF_CLASS BY ACCESS;
AUDIT EXECUTE ON ADMIN.P_VIEW_DANGKY_SV BY ACCESS;
AUDIT EXECUTE ON ADMIN.P_DELETE_DANGKY_SV BY ACCESS;
AUDIT EXECUTE ON ADMIN.P_REGISTER_DANGKY_SV BY ACCESS;

-- ==============================================
-- Câu 3: Fine-Grained Audit (FGA theo điều kiện)
-- ==============================================
-- a. Cập nhật điểm nhưng không phải NV PKT
BEGIN
  DBMS_FGA.DROP_POLICY('ADMIN', 'DANGKY', 'fga_diem_update');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

BEGIN
  DBMS_FGA.ADD_POLICY(
    object_schema   => 'ADMIN',
    object_name     => 'DANGKY',
    policy_name     => 'fga_diem_update',
    audit_condition => 'SYS_CONTEXT(''USERENV'', ''SESSION_USER'') NOT IN (
                         SELECT MANV FROM ADMIN.NHANVIEN WHERE VAITRO = ''NV PKT'')',
    audit_column    => 'DIEMTH,DIEMQT,DIEMCK,DIEMTK',
    enable          => TRUE,
    statement_types => 'UPDATE'
  );
END;
/

-- b. Xem/sửa lương hoặc phụ cấp nhưng không phải NV TCHC
BEGIN
  DBMS_FGA.DROP_POLICY('ADMIN', 'NHANVIEN', 'fga_luong_read_write');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

BEGIN
  DBMS_FGA.ADD_POLICY(
    object_schema   => 'ADMIN',
    object_name     => 'NHANVIEN',
    policy_name     => 'fga_luong_read_write',
    audit_condition => 'SYS_CONTEXT(''USERENV'', ''SESSION_USER'') NOT IN (
                         SELECT MANV FROM ADMIN.NHANVIEN WHERE VAITRO = ''NV TCHC'')',
    audit_column    => 'LUONG,PHUCAP',
    enable          => TRUE,
    statement_types => 'SELECT,UPDATE'
  );
END;
/

-- c. SV thao tác INSERT/DELETE/UPDATE sai hoặc ngoài thời gian cho phép
BEGIN
  DBMS_FGA.DROP_POLICY('ADMIN', 'DANGKY', 'fga_sv_illegal_edit');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

BEGIN
  DBMS_FGA.ADD_POLICY(
    object_schema   => 'ADMIN',
    object_name     => 'DANGKY',
policy_name     => 'fga_sv_illegal_edit',
    audit_condition => 'MASV != SYS_CONTEXT(''USERENV'', ''SESSION_USER'') 
                        OR F_CHECK_14_DAYS(MAMM) = FALSE',
    statement_types => 'INSERT,DELETE,UPDATE',
    enable          => TRUE
  );
END;
/

-- ==============================================
-- Câu 4: Xem dữ liệu nhật ký audit
-- ==============================================
-- Xem Standard Audit
SELECT USERNAME, ACTION_NAME, OBJ_NAME, RETURNCODE,
       TO_CHAR(TIMESTAMP, 'DD-MM-YYYY HH24:MI:SS') AS AUDIT_TIME
FROM DBA_AUDIT_TRAIL
WHERE OBJ_NAME IN (
  'NHANVIEN', 'SINHVIEN', 'DANGKY',
  'V_NHANVIEN_TRGĐV', 'V_MOMON_GV', 'V_MOMON_PDT', 'V_MOMON_TRGDV', 'V_MOMON_SV',
  'P_VIEW_SCORE_STUDENT_OF_CLASS', 'P_VIEW_DANGKY_SV', 'P_DELETE_DANGKY_SV', 'P_REGISTER_DANGKY_SV'
)
ORDER BY TIMESTAMP DESC;

-- Xem Fine-Grained Audit
SELECT DB_USER, OBJECT_NAME, SQL_TEXT, TIMESTAMP
FROM DBA_FGA_AUDIT_TRAIL
ORDER BY TIMESTAMP DESC;