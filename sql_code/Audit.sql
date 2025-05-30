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
AUDIT SELECT, INSERT, UPDATE, DELETE ON admin.NHANVIEN BY ACCESS;
AUDIT SELECT, INSERT, UPDATE, DELETE ON admin.SINHVIEN BY ACCESS;
AUDIT SELECT, INSERT, UPDATE, DELETE ON admin.DANGKY BY ACCESS;
AUDIT SELECT, INSERT, UPDATE, DELETE ON admin.MOMON BY ACCESS;
AUDIT SELECT, INSERT, UPDATE, DELETE ON admin.HOCPHAN BY ACCESS;
AUDIT SELECT, INSERT, UPDATE, DELETE ON admin.DONVI BY ACCESS;

AUDIT SELECT ON admin.v_nhanvien_nvcb BY ACCESS;
AUDIT SELECT ON admin.v_nhanvien_trgđv BY ACCESS;
AUDIT SELECT ON admin.v_momon_gv BY ACCESS;
AUDIT SELECT ON admin.v_momon_pdt BY ACCESS;
AUDIT SELECT ON admin.v_momon_trgdv BY ACCESS;
AUDIT SELECT ON admin.v_momon_sv BY ACCESS;
AUDIT SELECT ON admin.v_ds_khoa BY ACCESS;
AUDIT SELECT ON admin.v_ds_donvi BY ACCESS;

-- Procedure
AUDIT EXECUTE ON admin.P_VIEW_SCORE_STUDENT_OF_CLASS BY ACCESS;
AUDIT EXECUTE ON admin.P_VIEW_DANGKY_SV BY ACCESS;
AUDIT EXECUTE ON admin.P_DELETE_DANGKY_SV BY ACCESS;
AUDIT EXECUTE ON admin.P_REGISTER_DANGKY_SV BY ACCESS;
AUDIT EXECUTE ON admin.P_UPDATE_SINHVIEN BY ACCESS;
AUDIT EXECUTE ON admin.P_TAO_USER_VA_GRANT_ROLE BY ACCESS;

AUDIT EXECUTE ON admin.F_GET_CUR_SEM BY ACCESS;
AUDIT EXECUTE ON admin.F_GET_USER_ROLE BY ACCESS;
AUDIT EXECUTE ON admin.F_VPD_SINHVIEN_SELECT BY ACCESS;
AUDIT EXECUTE ON admin.F_VPD_SINHVIEN_UPDATE BY ACCESS;
AUDIT EXECUTE ON admin.F_VPD_SINHVIEN_ID BY ACCESS;
AUDIT EXECUTE ON admin.F_VPD_DANGKY_SELECT BY ACCESS;
AUDIT EXECUTE ON admin.F_VPD_DANGKY_U BY ACCESS;
AUDIT EXECUTE ON admin.F_VPD_DANGKY_ID BY ACCESS;


-- ==============================================
-- Câu 3: Fine-Grained Audit (FGA theo điều kiện)
-- ==============================================
-- a. Cập nhật điểm nhưng không phải NV PKT
--  TẠO BẢNG LƯU DANH SÁCH NHÂN VIÊN PHÒNG KHẢO THÍ (NV PKT)
CREATE TABLE t_nv_pkt (
    manv VARCHAR2(20) PRIMARY KEY
);

--  CHÈN NHỮNG NHÂN VIÊN CÓ VAITRO = 'NV PKT' VÀO BẢNG TRÊN
INSERT INTO t_nv_pkt (manv)
SELECT manv FROM admin.nhanvien WHERE vaitro = 'NV PKT';

COMMIT;

--  TẠO CONTEXT ĐỂ LƯU TRẠNG THÁI NGƯỜI DÙNG (PKT HAY KHÔNG)
CREATE OR REPLACE CONTEXT ctx_user USING pkg_ctx_pkt ACCESSED GLOBALLY;

--  TẠO PACKAGE ĐỂ THIẾT LẬP CONTEXT TỰ ĐỘNG
CREATE OR REPLACE PACKAGE pkg_ctx_pkt IS
  PROCEDURE set_ctx;
END;
/
CREATE OR REPLACE PACKAGE BODY pkg_ctx_pkt IS
  PROCEDURE set_ctx IS
    v_count NUMBER;
  BEGIN
    SELECT COUNT(*) INTO v_count
    FROM t_nv_pkt
    WHERE manv = SYS_CONTEXT('USERENV', 'SESSION_USER');

    IF v_count > 0 THEN
      DBMS_SESSION.SET_CONTEXT('ctx_user', 'is_pkt', '1');
    ELSE
      DBMS_SESSION.SET_CONTEXT('ctx_user', 'is_pkt', '0');
    END IF;
  END;
END;
/

-- GỌI THỦ CÔNG ĐỂ SET CONTEXT KHI ĐĂNG NHẬP
BEGIN
  pkg_ctx_pkt.set_ctx;
END;
/

-- XÓA CHÍNH SÁCH FGA CŨ (NẾU ĐÃ TỒN TẠI)
BEGIN
  DBMS_FGA.DROP_POLICY('ADMIN', 'DANGKY', 'fga_diem_update');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

-- THÊM CHÍNH SÁCH FGA MỚI: KIỂM TRA UPDATE TRÁI PHÉP ĐIỂM
BEGIN
  DBMS_FGA.ADD_POLICY(
    object_schema       => 'ADMIN',
    object_name         => 'DANGKY',
    policy_name         => 'fga_diem_update',
    audit_condition     => 'SYS_CONTEXT(''ctx_user'', ''is_pkt'') = ''0''', -- Không phải NV PKT
    audit_column        => 'DIEMTH, DIEMQT, DIEMCK, DIEMTK',
    statement_types     => 'UPDATE',
    audit_column_opts   => DBMS_FGA.ANY_COLUMNS,
    enable              => TRUE
  );
END;
/
-- b. Xem/sửa lương hoặc phụ cấp nhưng không phải NV TCHC
--  Tạo bảng chứa NV TCHC 
CREATE TABLE t_nv_tchc (
    manv VARCHAR2(20) PRIMARY KEY
);

--  Insert danh sách nhân viên TCHC 
INSERT INTO t_nv_tchc (manv)
SELECT manv FROM admin.nhanvien WHERE vaitro = 'NV TCHC';

COMMIT;

--  Tạo context để lưu trạng thái người dùng
CREATE OR REPLACE CONTEXT ctx_user USING pkg_ctx;

--  Tạo package để thiết lập context khi đăng nhập
CREATE OR REPLACE PACKAGE pkg_ctx IS
  PROCEDURE set_ctx;
END;
/

CREATE OR REPLACE PACKAGE BODY pkg_ctx IS
  PROCEDURE set_ctx IS
    v_count NUMBER;
  BEGIN
    SELECT COUNT(*) INTO v_count
    FROM t_nv_tchc
    WHERE manv = SYS_CONTEXT('USERENV', 'SESSION_USER');

    IF v_count > 0 THEN
      DBMS_SESSION.SET_CONTEXT('ctx_user', 'is_tchc', '1');
    ELSE
      DBMS_SESSION.SET_CONTEXT('ctx_user', 'is_tchc', '0');
    END IF;
  END;
END;
/

--  Gọi thủ công 1 lần để set context cho user hiện tại (hoặc làm trong trigger login)
BEGIN
  pkg_ctx.set_ctx;
END;
/

--  Xóa chính sách FGA cũ nếu tồn tại
BEGIN
  DBMS_FGA.DROP_POLICY('ADMIN', 'NHANVIEN', 'fga_luong_read_write');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

--  Thêm lại chính sách FGA mới, sử dụng context
BEGIN
  DBMS_FGA.ADD_POLICY(
    object_schema   => 'ADMIN',
    object_name     => 'NHANVIEN',
    policy_name     => 'fga_luong_read_write',
    audit_condition => 'SYS_CONTEXT(''ctx_user'', ''is_tchc'') = ''0''',
    audit_column    => 'LUONG,PHUCAP',
    enable          => TRUE,
    statement_types => 'SELECT,UPDATE',
    audit_column_opts => DBMS_FGA.ANY_COLUMNS
  );
END;
/


-- c. SV thao tác INSERT/DELETE/UPDATE sai hoặc ngoài thời gian cho phép
-- c. SV thao tác INSERT/DELETE/UPDATE sai (khác chính mình)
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
    audit_condition => 'MASV != SYS_CONTEXT(''USERENV'', ''SESSION_USER'')',
    statement_types => 'INSERT,DELETE,UPDATE',
    enable          => TRUE
  );
END;
/


-- ==============================================
-- Câu 4: Xem dữ liệu nhật ký audit
-- ==============================================
-- Xem Standard Audit
SELECT
    USERNAME,
    ACTION_NAME,
    OBJ_NAME,
    RETURNCODE,
    TO_CHAR(TIMESTAMP, 'DD-MM-YYYY HH24:MI:SS') AS AUDIT_TIME
FROM DBA_AUDIT_TRAIL
WHERE OBJ_NAME IN (
    'NHANVIEN', 'SINHVIEN', 'DANGKY', 'MOMON', 'HOCPHAN', 'DONVI',
    'V_NHANVIEN_NVCB', 'V_NHANVIEN_TRGĐV', 'V_MOMON_GV', 'V_MOMON_PDT',
    'V_MOMON_TRGDV', 'V_MOMON_SV', 'V_DS_KHOA', 'V_DS_DONVI',
    'P_VIEW_SCORE_STUDENT_OF_CLASS', 'P_VIEW_DANGKY_SV',
    'P_DELETE_DANGKY_SV', 'P_REGISTER_DANGKY_SV', 'P_UPDATE_SINHVIEN',
    'P_TAO_USER_VA_GRANT_ROLE', 'F_GET_CUR_SEM', 'F_GET_USER_ROLE',
    'F_VPD_SINHVIEN_SELECT', 'F_VPD_SINHVIEN_UPDATE', 'F_VPD_SINHVIEN_ID',
    'F_VPD_DANGKY_SELECT', 'F_VPD_DANGKY_U', 'F_VPD_DANGKY_ID'
)
ORDER BY TIMESTAMP DESC;

SELECT
  DB_USER,
  OBJECT_SCHEMA,
  OBJECT_NAME,
  POLICY_NAME,
  STATEMENT_TYPE,
  SQL_TEXT,
  TIMESTAMP AS AUDIT_TIME,
  SESSION_ID,
  OS_USER,
  USERHOST
FROM
  DBA_FGA_AUDIT_TRAIL
ORDER BY
  TIMESTAMP DESC;
