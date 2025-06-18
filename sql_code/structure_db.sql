-- Đăng nhập vào tài khoản sys để thao tác
ALTER SESSION SET CONTAINER = cdb$root;

BEGIN
    -- Kiểm tra sự tồn tại của PDB
    DECLARE
        v_pdb_count INTEGER;
    BEGIN
        -- Kiểm tra xem PDB có tồn tại trong CDB không
        SELECT
            COUNT(*)
        INTO v_pdb_count
        FROM
            v$pdbs
        WHERE
            name = 'PDBQLDLNB';

        -- Nếu PDB tồn tại, thực hiện xóa
        IF v_pdb_count > 0 THEN
            -- đóng pdb trước khi xóa 
            BEGIN
                EXECUTE IMMEDIATE 'ALTER PLUGGABLE DATABASE PDBQLDLNB CLOSE IMMEDIATE';
            EXCEPTION
                WHEN OTHERS THEN
                    IF sqlcode != -65020 THEN
                        RAISE;
                    END IF;
            END;
            -- Xóa PDB và các tệp dữ liệu liên quan
            EXECUTE IMMEDIATE 'DROP PLUGGABLE DATABASE PDBQLDLNB INCLUDING DATAFILES';
            EXECUTE IMMEDIATE 'ALTER SESSION SET CONTAINER = CDB$ROOT';
            dbms_output.put_line('PDB pdbQLDLNB đã được xóa thành công.');
        ELSE
            dbms_output.put_line('PDB pdbQLDLNB không tồn tại.');
        END IF;

    END;
END;
/

CREATE PLUGGABLE DATABASE pdbqldlnb
  ADMIN USER admin IDENTIFIED BY 123 ROLES = (dba)
--   FILE_NAME_CONVERT = ('/opt/oracle/oradata/XE/pdbseed/', '/opt/oracle/oradata/XE/pdbqldlnb/')
  ;


ALTER PLUGGABLE DATABASE pdbqldlnb OPEN;

ALTER SESSION SET CONTAINER = pdbqldlnb;

ALTER USER admin QUOTA UNLIMITED ON system;

GRANT CREATE USER TO admin;

GRANT CREATE SESSION, ALTER USER, DROP USER TO admin;

GRANT GRANT ANY ROLE TO admin;

ALTER SESSION SET CONTAINER = pdbqldlnb;

ALTER SESSION SET current_schema = admin;

--ALTER SESSION SET CONTAINER = CDB$ROOT;
-- Đăng nhập vào tài khoản pdb_admin để tạo dữ liệu
-- Tạo bảng NHANVIEN
CREATE TABLE nhanvien (
    manv   VARCHAR2(10) PRIMARY KEY,
    hoten  VARCHAR2(100),
    phai   VARCHAR2(5),
    ngsinh DATE,
    luong  NUMBER(10, 2),
    phucap NUMBER(10, 2),
    dt     VARCHAR2(15),
    vaitro VARCHAR2(20)
        CONSTRAINT chk_vaitro CHECK ( vaitro IN ( 'NVCB', 'GV', 'NV PĐT', 'NV PKT', 'NV TCHC',
                                                  'NV CTSV', 'TRGĐV' ) ),
    madv   VARCHAR2(10)
);

-- Tạo bảng SINHVIEN
CREATE TABLE sinhvien (
    masv      VARCHAR2(10) PRIMARY KEY,
    hoten     VARCHAR2(100),
    phai      VARCHAR2(5),
    ngsinh    DATE,
    dchi      VARCHAR2(200),
    dt        VARCHAR2(15),
    khoa      VARCHAR2(10),
    tinhtrang VARCHAR2(50)
);

-- Tạo bảng DONVI
CREATE TABLE donvi (
    madv   VARCHAR2(10) PRIMARY KEY,
    tendv  VARCHAR2(100),
    loaidv VARCHAR2(20)
        CONSTRAINT chk_loaidv CHECK ( loaidv IN ( 'Khoa', 'Phòng' ) ),
    trgdv  VARCHAR2(10)
);

-- Tạo bảng HOCPHAN
CREATE TABLE hocphan (
    mahp  VARCHAR2(10) PRIMARY KEY,
    tenhp VARCHAR2(100),
    sotc  NUMBER(2),
    stlt  NUMBER(2),
    stth  NUMBER(2),
    madv  VARCHAR2(10)
);

-- Tạo bảng MOMON
CREATE TABLE momon (
    mamm VARCHAR2(10) PRIMARY KEY,
    mahp VARCHAR2(10),
    magv VARCHAR2(10),
    hk   NUMBER(1),
    nam  NUMBER(4)
);

-- Tạo bảng DANGKY
CREATE TABLE dangky (
    masv   VARCHAR2(10),
    mamm   VARCHAR2(10),
    diemth NUMBER(4, 2),
    diemqt NUMBER(4, 2),
    diemck NUMBER(4, 2),
    diemtk NUMBER(4, 2),
    PRIMARY KEY (masv, mamm)
);

-- 2. TẠO CÁC RÀNG BUỘC KHÓA NGOẠI
ALTER TABLE nhanvien
    ADD CONSTRAINT fk_nhanvien_donvi FOREIGN KEY ( madv )
        REFERENCES donvi ( madv );

ALTER TABLE sinhvien
    ADD CONSTRAINT fk_sinhvien_khoa FOREIGN KEY ( khoa )
        REFERENCES donvi ( madv );

ALTER TABLE donvi
    ADD CONSTRAINT fk_donvi_truongdv FOREIGN KEY ( trgdv )
        REFERENCES nhanvien ( manv );

ALTER TABLE hocphan
    ADD CONSTRAINT fk_hocphan_donvi FOREIGN KEY ( madv )
        REFERENCES donvi ( madv );

ALTER TABLE momon
    ADD CONSTRAINT fk_momon_hocphan FOREIGN KEY ( mahp )
        REFERENCES hocphan ( mahp );

ALTER TABLE momon
    ADD CONSTRAINT fk_momon_gv FOREIGN KEY ( magv )
        REFERENCES nhanvien ( manv );

ALTER TABLE dangky
    ADD CONSTRAINT fk_dangky_sinhvien FOREIGN KEY ( masv )
        REFERENCES sinhvien ( masv );

ALTER TABLE dangky
    ADD CONSTRAINT fk_dangky_momon FOREIGN KEY ( mamm )
        REFERENCES momon ( mamm );


-- Tạo một số object để test trên app
-- Tạo các role

CREATE ROLE "SV";

CREATE ROLE "NVCB";

CREATE ROLE "GV";

CREATE ROLE "NV PĐT";

CREATE ROLE "NV PKT";

CREATE ROLE "NV TCHC";

CREATE ROLE "NV CTSV";

CREATE ROLE "TRGĐV";

-- Procedure: Tạo user
CREATE OR REPLACE PROCEDURE p_tao_user_va_grant_role AS
    v_sql  VARCHAR2(1000);
    v_role VARCHAR2(100);
BEGIN
    -- Tạo user cho sinh viên
    FOR sv IN (
        SELECT masv FROM sinhvien
    ) LOOP
        BEGIN
            -- Tạo user (tên và mật khẩu là MASV)
            v_sql := 'CREATE USER "' || sv.masv || '" IDENTIFIED BY "' || sv.masv || '"';
            EXECUTE IMMEDIATE v_sql;

            -- Cấp quyền cơ bản
            EXECUTE IMMEDIATE 'GRANT CONNECT, RESOURCE TO "' || sv.masv || '"';

            -- Gán ROLE SV
            EXECUTE IMMEDIATE 'GRANT SV TO "' || sv.masv || '"';
        EXCEPTION
            WHEN OTHERS THEN
                DBMS_OUTPUT.put_line('Lỗi khi tạo user sinh viên ' || sv.masv || ': ' || SQLERRM);
        END;
    END LOOP;

    -- Tạo user cho nhân viên
    FOR nv IN (
        SELECT manv, vaitro FROM nhanvien
    ) LOOP
        BEGIN
            -- Tạo user (tên và mật khẩu là MANV)
            v_sql := 'CREATE USER "' || nv.manv || '" IDENTIFIED BY "' || nv.manv || '"';
            EXECUTE IMMEDIATE v_sql;

            -- Cấp quyền cơ bản
            EXECUTE IMMEDIATE 'GRANT CONNECT, RESOURCE TO "' || nv.manv || '"';

            -- Gán ROLE theo VAITRO
            v_role := nv.vaitro;
            EXECUTE IMMEDIATE 'GRANT "' || v_role || '" TO "' || nv.manv || '"';
        EXCEPTION
            WHEN OTHERS THEN
                DBMS_OUTPUT.put_line('Lỗi khi tạo user nhân viên ' || nv.manv || ': ' || SQLERRM);
        END;
    END LOOP;

END;
/

-- setup cho việc sao lưu bằng data bump
-- Tạo folder lưu trữ file dump cho backup dữ liệu 
CREATE OR REPLACE DIRECTORY dpdir AS '/opt/oracle/admin/XE/dpdump/';

-- Tạo admin phục vụ cho backup
CREATE USER backup_admin IDENTIFIED BY 123 QUOTA UNLIMITED ON system;
GRANT CONNECT, RESOURCE TO backup_admin;

GRANT DATAPUMP_IMP_FULL_DATABASE TO backup_admin;
GRANT DATAPUMP_EXP_FULL_DATABASE TO backup_admin;

GRANT READ, WRITE ON DIRECTORY dpdir TO backup_admin;

--SETUP cho việc phục hồi băng flashback, CHẠY  BẰNG SQLPLUS
--SHUTDOWN IMMEDIATE;
--STARTUP MOUNT;
--
--
---- Bật ARCHIVELOG
--ALTER DATABASE ARCHIVELOG;
--
---- Bật Flashback
--ALTER DATABASE FLASHBACK ON;
--
---- Mở database lại
--ALTER DATABASE OPEN;

ALTER SESSION SET CONTAINER = CDB$ROOT;

-- Thiết lập thư mục và dung lượng cho Flash Recovery Area (FRA)
ALTER SYSTEM SET DB_RECOVERY_FILE_DEST = '/opt/oracle/FRA' SCOPE=BOTH;
ALTER SYSTEM SET DB_RECOVERY_FILE_DEST_SIZE = 10G SCOPE=BOTH;

-- Chuyển vào đúng PDB và schema
ALTER SESSION SET CONTAINER = PDBQLDLNB;
ALTER SESSION SET current_schema = admin;

-- Bật Row Movement cho tất cả các bảng (bắt buộc cho Flashback Table)
--ALTER TABLE SINHVIEN ENABLE ROW MOVEMENT;
--ALTER TABLE DANGKY ENABLE ROW MOVEMENT;
--ALTER TABLE DONVI ENABLE ROW MOVEMENT;
--ALTER TABLE HOCPHAN ENABLE ROW MOVEMENT;
--ALTER TABLE MOMON ENABLE ROW MOVEMENT;
--ALTER TABLE NHANVIEN ENABLE ROW MOVEMENT;

--  Tạo Flashback Data Archive để lưu lịch sử dài ngày
-- Cấp quyền cần thiết
GRANT FLASHBACK ARCHIVE ADMINISTER TO admin;

-- Tạo tablespace lưu trữ
CREATE TABLESPACE fda_ts 
DATAFILE '/opt/oracle/oradata/fda01.dbf' 
SIZE 100M AUTOEXTEND ON;

-- Tạo Flashback Archive
CREATE FLASHBACK ARCHIVE fda_archive 
TABLESPACE fda_ts 
RETENTION 30 DAY;

-- Gán các bảng cần theo dõi
ALTER TABLE SINHVIEN FLASHBACK ARCHIVE fda_archive;
ALTER TABLE DANGKY FLASHBACK ARCHIVE fda_archive;
ALTER TABLE DONVI FLASHBACK ARCHIVE fda_archive;
ALTER TABLE HOCPHAN FLASHBACK ARCHIVE fda_archive;
ALTER TABLE MOMON FLASHBACK ARCHIVE fda_archive;
ALTER TABLE NHANVIEN FLASHBACK ARCHIVE fda_archive;


GRANT FLASHBACK ANY TABLE TO admin;
GRANT SELECT ON V$DATABASE TO admin;
GRANT EXECUTE ON DBMS_FLASHBACK TO admin;

-- SETUP sao lưu hằng ngày
BEGIN
  -- Xóa job nếu đã tồn tại
  BEGIN
    DBMS_SCHEDULER.drop_job('EXPDP_DAILY_BACKUP_JOB', force => TRUE);
  EXCEPTION
    WHEN OTHERS THEN
      IF SQLCODE != -27475 THEN  -- ORA-27475: job does not exist
        RAISE;
      END IF;
  END;

  --tần suất 3 phút 1 lần
  DBMS_SCHEDULER.create_job (
    job_name        => 'EXPDP_DAILY_BACKUP_JOB',
    job_type        => 'EXECUTABLE',
    job_action      => '/opt/oracle/scripts/backup/backup.sh',
    start_date      => SYSTIMESTAMP,
    repeat_interval => 'FREQ=MINUTELY;INTERVAL=3',
    enabled         => TRUE,
    comments        => 'Backup schema admin mỗi 3 phút'
  );
END;
/

CREATE OR REPLACE PROCEDURE create_user_with_base_privileges (
    p_username IN VARCHAR2,
    p_password IN VARCHAR2
) AUTHID CURRENT_USER IS
BEGIN
    EXECUTE IMMEDIATE 'CREATE USER ' || p_username || ' IDENTIFIED BY "' || p_password || '"';
    EXECUTE IMMEDIATE 'GRANT CREATE SESSION TO ' || p_username;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE;
END;
/
