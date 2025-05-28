ALTER SESSION SET CONTAINER = PDBQLDLNB;
ALTER SESSION SET CURRENT_SCHEMA = admin;
------------------------------------- CÀI ĐẶT FUNCTION -------------------------------------
--------------------------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION f_get_cur_sem RETURN NUMBER IS
    v_month NUMBER := TO_NUMBER ( to_char(sysdate, 'MM') );
BEGIN
    IF v_month BETWEEN 9 AND 12 THEN
        RETURN 1;
    ELSIF v_month BETWEEN 1 AND 4 THEN
        RETURN 2;
    ELSE
        RETURN 3;
    END IF;
END;
/

-- Xác định vai trò của người dùng
CREATE OR REPLACE FUNCTION f_get_user_role RETURN VARCHAR2 IS
    v_count NUMBER;
    v_role VARCHAR2(20);
BEGIN
    -- Kiểm tra tồn tại trong bảng nhân viên
    SELECT COUNT(*) INTO v_count
    FROM nhanvien
    WHERE manv = sys_context('USERENV', 'SESSION_USER');

    IF v_count > 0 THEN
        SELECT VAITRO into v_role
        FROM admin.nhanvien
        WHERE manv = sys_context('USERENV', 'SESSION_USER');
        RETURN v_role;      
    END IF;

    RETURN 'SV';
END;
/

-- Function: chính sách xem trên bảng SINHVIEN
CREATE OR REPLACE FUNCTION F_VPD_SINHVIEN_SELECT (
    p_schema VARCHAR2,
    p_object VARCHAR2
) RETURN VARCHAR2 IS
    v_user VARCHAR2(10) := sys_context('USERENV', 'SESSION_USER');
    v_role VARCHAR2(20) := f_get_user_role;
    v_department  VARCHAR2(10);
BEGIN
    -- PCTSV và PDT có thể xem tất cả
    IF v_role IN ('NV CTSV','NV PĐT') THEN
        RETURN '1=1';
    -- GV xem SV cùng khoa
    ELSIF v_role = 'GV' THEN
        SELECT madv INTO v_department
        FROM admin.nhanvien
        WHERE manv = v_user;
        
        RETURN 'KHOA = ''' || v_department || '''';
    -- SV được xem thông tin chính mình
    ELSE
        RETURN 'MASV = ''' || v_user || '''';
    END IF;    
END;
/

CREATE OR REPLACE FUNCTION F_VPD_SINHVIEN_UPDATE (
    object_schema VARCHAR2,
    object_name   VARCHAR2
) RETURN VARCHAR2 AS
    v_user VARCHAR2(30) := SYS_CONTEXT('USERENV', 'SESSION_USER');
    v_role VARCHAR2(20);
BEGIN
    IF v_user LIKE 'SV%' THEN
        BEGIN
            SELECT 'SV' INTO v_role FROM sinhvien WHERE masv = v_user;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
        END;
        RETURN 'masv = ''' || v_user || '''';

    ELSIF v_user LIKE 'NV%' THEN
        BEGIN
            SELECT vaitro INTO v_role FROM nhanvien WHERE manv = v_user;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
        END;

        IF v_role = 'NV CTSV' OR v_role = 'NV PĐT' THEN
            RETURN '1=1';
        ELSE
            RETURN '1=0';
        END IF;

    ELSE
        RETURN '1=0';
    END IF;
END;
/

CREATE OR REPLACE FUNCTION F_VPD_SINHVIEN_ID (
    object_schema VARCHAR2,
    object_name   VARCHAR2
) RETURN VARCHAR2 AS
    v_user VARCHAR2(30) := SYS_CONTEXT('USERENV', 'SESSION_USER');
    v_role VARCHAR2(20);
BEGIN
    IF v_user LIKE 'NV%' THEN
        BEGIN
            SELECT vaitro INTO v_role FROM nhanvien WHERE manv = v_user;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
        END;

        IF v_role = 'NV CTSV' THEN
            RETURN '1=1';
        ELSE
            RETURN '1=0';
        END IF;
    ELSE
        RETURN '1=0';
    END IF;
END;
/

CREATE OR REPLACE FUNCTION F_VPD_DANGKY_SELECT (
    object_schema VARCHAR2,
    object_name   VARCHAR2
) RETURN VARCHAR2 AS
    v_user   VARCHAR2(30) := SYS_CONTEXT('USERENV', 'SESSION_USER');
    v_role   VARCHAR2(20);
    v_day    NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'DD'));
    v_month  NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'MM'));
    v_year   NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'YYYY'));
BEGIN
    -- Xác định vai trò của user hiện tại
    IF v_user LIKE 'SV%' THEN
        BEGIN
            SELECT 'SV' INTO v_role
            FROM sinhvien
            WHERE masv = v_user;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                RETURN '1=0';
        END;
    
    ELSIF v_user LIKE 'NV%' THEN
        BEGIN
            SELECT vaitro INTO v_role
            FROM nhanvien
            WHERE manv = v_user;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                RETURN '1=0';
        END;
    
    ELSE
        RETURN '1=0';  -- Không phải SV/NV
    END IF;

    -- Phân quyền theo vai trò
    IF v_role = 'SV' THEN
        RETURN 'masv = ''' || v_user || '''';

    ELSIF v_role = 'NV PĐT' THEN
        RETURN 'EXISTS (SELECT 1 FROM momon m ' ||
               'WHERE m.mamm = mamm AND m.nam = ' || v_year || ' AND ( ' ||
               '(m.hk = 1 AND ' || v_month || ' = 9 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 2 AND ' || v_month || ' = 1 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 3 AND ' || v_month || ' = 5 AND ' || v_day || ' <= 30))) ' ||
               'AND diemth IS NULL AND diemqt IS NULL AND diemck IS NULL AND diemtk IS NULL';

    ELSIF v_role = 'NV PKT' THEN
        RETURN '1=1';

    ELSIF v_role = 'GV' THEN
        RETURN 'mamm IN (SELECT mamm FROM momon WHERE magv = ''' || v_user || ''')';

    ELSE
        RETURN '1=0';
    END IF;
END;
/
--
CREATE OR REPLACE FUNCTION F_VPD_DANGKY_U (
    object_schema VARCHAR2,
    object_name   VARCHAR2
) RETURN VARCHAR2 AS
    v_user   VARCHAR2(30) := SYS_CONTEXT('USERENV', 'SESSION_USER');
    v_role   VARCHAR2(20);
    v_day    NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'DD'));
    v_month  NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'MM'));
    v_year   NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'YYYY'));
BEGIN
    -- Xác định vai trò
    IF v_user LIKE 'SV%' THEN
        BEGIN
            SELECT 'SV' INTO v_role
            FROM sinhvien WHERE masv = v_user;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
        END;
    
    ELSIF v_user LIKE 'NV%' THEN
        BEGIN
            SELECT vaitro INTO v_role
            FROM nhanvien WHERE manv = v_user;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
        END;
    ELSE
        RETURN '1=0';
    END IF;

    -- Quyền UPDATE
    IF v_role = 'SV' THEN
        RETURN 'masv = ''' || v_user || ''' AND ' ||
               'EXISTS (SELECT 1 FROM momon m ' ||
               'WHERE m.mamm = mamm AND m.nam = ' || v_year || ' AND ( ' ||
               '(m.hk = 1 AND ' || v_month || ' = 9 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 2 AND ' || v_month || ' = 1 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 3 AND ' || v_month || ' = 5 AND ' || v_day || ' <= 30))) ' ||
               'AND diemth IS NULL AND diemqt IS NULL AND diemck IS NULL AND diemtk IS NULL';
    
    ELSIF v_role = 'NV PĐT' THEN
        RETURN 'EXISTS (SELECT 1 FROM momon m ' ||
               'WHERE m.mamm = mamm AND m.nam = ' || v_year || ' AND ( ' ||
               '(m.hk = 1 AND ' || v_month || ' = 9 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 2 AND ' || v_month || ' = 1 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 3 AND ' || v_month || ' = 5 AND ' || v_day || ' <= 30))) ' ||
               'AND diemth IS NULL AND diemqt IS NULL AND diemck IS NULL AND diemtk IS NULL';
    
    ELSIF v_role = 'NV PKT' THEN
        RETURN '1=1';

    ELSE
        RETURN '1=0';
    END IF;
END;
/

-- 
CREATE OR REPLACE FUNCTION F_VPD_DANGKY_ID (
    object_schema VARCHAR2,
    object_name   VARCHAR2
) RETURN VARCHAR2 AS
    v_user   VARCHAR2(30) := SYS_CONTEXT('USERENV', 'SESSION_USER');
    v_role   VARCHAR2(20);
    v_day    NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'DD'));
    v_month  NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'MM'));
    v_year   NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'YYYY'));
BEGIN
    -- Xác định vai trò
    IF v_user LIKE 'SV%' THEN
        BEGIN
            SELECT 'SV' INTO v_role
            FROM sinhvien WHERE masv = v_user;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
        END;

    ELSIF v_user LIKE 'NV%' THEN
        BEGIN
            SELECT vaitro INTO v_role
            FROM nhanvien WHERE manv = v_user;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
        END;
    ELSE
        RETURN '1=0';
    END IF;

    -- Quyền INSERT & DELETE
    IF v_role = 'SV' THEN
        RETURN 'masv = ''' || v_user || ''' AND ' ||
               'EXISTS (SELECT 1 FROM momon m ' ||
               'WHERE m.mamm = mamm AND m.nam = ' || v_year || ' AND ( ' ||
               '(m.hk = 1 AND ' || v_month || ' = 9 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 2 AND ' || v_month || ' = 1 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 3 AND ' || v_month || ' = 5 AND ' || v_day || ' <= 30))) AND ' ||
               'DIEMTH IS NULL AND DIEMQT IS NULL AND DIEMCK IS NULL AND DIEMTK IS NULL';

    ELSIF v_role = 'NV PĐT' THEN
        RETURN 'EXISTS (SELECT 1 FROM momon m ' ||
               'WHERE m.mamm = mamm AND m.nam = ' || v_year || ' AND ( ' ||
               '(m.hk = 1 AND ' || v_month || ' = 9 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 2 AND ' || v_month || ' = 1 AND ' || v_day || ' <= 30) OR ' ||
               '(m.hk = 3 AND ' || v_month || ' = 5 AND ' || v_day || ' <= 30))) AND ' ||
               'DIEMTH IS NULL AND DIEMQT IS NULL AND DIEMCK IS NULL AND DIEMTK IS NULL';

    ELSE
        RETURN '1=0';
    END IF;
END;
/
------------------------------------- TẠO VIEW -------------------------------------
------------------------------------------------------------------------------------
-- View: xem thông tin của chính mình và chỉnh sửa DT hoặc DCHI.
CREATE OR REPLACE VIEW v_nhanvien_nvcb AS
    SELECT *
    FROM nhanvien
    WHERE manv = sys_context('USERENV', 'SESSION_USER');

-- View: TRGDV xem thông tin của nhân viên thuộc đơn vị của mình, trừ lương và phụ cấp.
CREATE OR REPLACE VIEW v_nhanvien_trgđv AS
    SELECT
        nv.manv, nv.hoten, nv.phai, nv.ngsinh, nv.dt, nv.vaitro, nv.madv, dv.tendv
    FROM admin.nhanvien nv, admin.donvi dv
    WHERE dv.madv = nv.madv AND dv.trgdv = sys_context('USERENV', 'SESSION_USER');

-- View: Phân công giảng dạy (bảng MOMON, hiện dòng do chính GV phụ trách)
CREATE OR REPLACE VIEW v_momon_gv AS
SELECT 
    mm.*, hp.TENHP, hp.SOTC, hp.STLT, hp.STTH
FROM 
    admin.momon mm
JOIN 
    admin.hocphan hp ON mm.mahp = hp.mahp
WHERE 
    mm.magv = sys_context('USERENV', 'SESSION_USER');

-- View: MOMON trong học kỳ hiện tại trong năm học đang diễn ra 
CREATE OR REPLACE VIEW v_momon_pdt AS
    SELECT *
    FROM admin.momon
    WHERE hk = f_get_cur_sem AND nam = TO_NUMBER(to_char(sysdate, 'YYYY'));

-- View: TRGĐV xem MOMON các dòng liên quan GV thuộc đơn vị
CREATE OR REPLACE VIEW v_momon_trgdv AS
    SELECT mm.*
    FROM admin.momon mm JOIN nhanvien nv ON mm.magv = nv.manv
    WHERE nv.madv = (SELECT madv FROM admin.nhanvien
                    WHERE manv = sys_context('USERENV', 'SESSION_USER'));

-- View: Sinh viên được xem danh sách môn mở của khoa
CREATE OR REPLACE VIEW v_momon_sv AS
    SELECT mm.*, hp.TENHP, hp.SOTC, hp.STTH, hp.STLT
    FROM admin.momon mm JOIN admin.hocphan  hp ON mm.mahp = hp.mahp
        JOIN admin.sinhvien sv ON sv.masv = sys_context('USERENV', 'SESSION_USER')
    WHERE hp.madv = sv.khoa;

-- View: Xem danh sách khoa
CREATE OR REPLACE VIEW v_ds_khoa AS
    SELECT MADV, TENDV
    FROM admin.DONVI
    WHERE LOAIDV = 'Khoa' ORDER BY TENDV;

-- View: Xem danh sách đơn vị
CREATE OR REPLACE VIEW v_ds_donvi AS
    SELECT MADV, TENDV
    FROM admin.DONVI
    ORDER BY TENDV;

------------------------------------- ÉP THỎA CHÍNH SÁCH VPD -------------------------------------
--------------------------------------------------------------------------------------------------
BEGIN
    DBMS_RLS.ADD_POLICY (
        object_schema   => 'ADMIN',
        object_name     => 'SINHVIEN',
        policy_name     => 'POL_SINHVIEN_SEL',
        function_schema => 'ADMIN',
        policy_function => 'F_VPD_SINHVIEN_SELECT',
        statement_types => 'SELECT',
        update_check    => TRUE
    );

    DBMS_RLS.ADD_POLICY (
        object_schema   => 'ADMIN',
        object_name     => 'SINHVIEN',
        policy_name     => 'POL_SINHVIEN_UPD',
        function_schema => 'ADMIN',
        policy_function => 'F_VPD_SINHVIEN_UPDATE',
        statement_types => 'UPDATE',
        update_check    => TRUE
    );

    DBMS_RLS.ADD_POLICY (
        object_schema   => 'ADMIN',
        object_name     => 'SINHVIEN',
        policy_name     => 'POL_SINHVIEN_ID',
        function_schema => 'ADMIN',
        policy_function => 'F_VPD_SINHVIEN_ID',
        statement_types => 'INSERT, DELETE',
        update_check    => TRUE
    );
END;
/

BEGIN
    DBMS_RLS.ADD_POLICY (
        object_schema   => 'ADMIN',
        object_name     => 'DANGKY',
        policy_name     => 'POL_DANGKY_SEL',
        function_schema => 'ADMIN',
        policy_function => 'F_VPD_DANGKY_SELECT',
        statement_types => 'SELECT',
        update_check    => TRUE
    );

    DBMS_RLS.ADD_POLICY (
        object_schema   => 'ADMIN',
        object_name     => 'DANGKY',
        policy_name     => 'POL_DANGKY_UPD',
        function_schema => 'ADMIN',
        policy_function => 'F_VPD_DANGKY_U',
        statement_types => 'UPDATE',
        update_check    => TRUE
    );

    DBMS_RLS.ADD_POLICY (
        object_schema   => 'ADMIN',
        object_name     => 'DANGKY',
        policy_name     => 'POL_DANGKY_ID',
        function_schema => 'ADMIN',
        policy_function => 'F_VPD_DANGKY_ID',
        statement_types => 'INSERT, DELETE',
        update_check    => TRUE
    );
END;
/

------------------------------------- CÀI ĐẶT PROCEDURE -----------------------------------
-------------------------------------------------------------------------------------------
--GV xem điểm của học sinh trong lớp 
CREATE OR REPLACE PROCEDURE admin.P_VIEW_SCORE_STUDENT_OF_CLASS (
    p_mamm IN admin.MOMON.MAMM%TYPE,
    p_cursor OUT SYS_REFCURSOR
)
IS
BEGIN
    OPEN p_cursor FOR
        SELECT dk.MASV, dk.DIEMTH, dk.DIEMQT, dk.DIEMCK, dk.DIEMTK
        FROM admin.DANGKY dk
        JOIN admin.MOMON mm ON mm.MAMM = dk.MAMM
        WHERE dk.MAMM = p_mamm AND mm.magv = sys_context('USERENV', 'SESSION_USER');
END;
/

--SV xem thông tin về lớp và điểm mà môn mình đã đăng ký
CREATE OR REPLACE PROCEDURE admin.P_VIEW_DANGKY_SV (
    p_cursor OUT SYS_REFCURSOR
)
IS
BEGIN
    OPEN p_cursor FOR
        select dk.*,hp.MAHP, hp.TENHP, mm.HK, mm.NAM from admin.HOCPHAN hp, admin.MOMON mm, admin.dangky dk WHERE dk.MAMM = mm.MAMM AND mm.MAHP = hp.MAHP;
END;
/

--SV cập nhật DT và DCHI của chính mình
CREATE OR REPLACE PROCEDURE ADMIN.P_UPDATE_SINHVIEN (
    v_dt    IN VARCHAR2,
    v_dchi  IN VARCHAR2
) AS
    v_masv VARCHAR2(30) := SYS_CONTEXT('USERENV', 'SESSION_USER');
BEGIN
    UPDATE admin.sinhvien
    SET dt = v_dt,
        dchi = v_dchi;
END;
/
--SV xóa lớp môn mình đã đăng ký
CREATE OR REPLACE PROCEDURE admin.P_DELETE_DANGKY_SV (
    p_mamm    IN  admin.DANGKY.MAMM%TYPE,
    p_ketqua  OUT NUMBER
)
IS
BEGIN
    DELETE FROM admin.dangky
    WHERE mamm = p_mamm;

    p_ketqua := SQL%ROWCOUNT;  -- Có  1 dòng bị xóa

EXCEPTION
    WHEN OTHERS THEN
        p_ketqua := 0; -- Lỗi bất kỳ cũng coi là thất bại
END;
/

--SV đăng ký môn học.
CREATE OR REPLACE PROCEDURE admin.P_REGISTER_DANGKY_SV (
    p_mamm    IN  admin.DANGKY.MAMM%TYPE,
    p_ketqua  OUT NUMBER
)
IS
    v_HK    NUMBER;
    v_NAM   NUMBER;
    v_day   NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'DD'));
    v_month NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'MM'));
    v_year  NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'YYYY'));
BEGIN
    -- Lấy học kỳ và năm của môn học cần đăng ký
    SELECT HK, NAM INTO v_HK, v_NAM
    FROM admin.MOMON
    WHERE MAMM = p_mamm;

    -- Kiểm tra năm hiện tại trùng với năm của môn học
    IF v_year = v_NAM THEN
        -- Kiểm tra điều kiện tháng tương ứng với học kỳ
        IF (v_HK = 1 AND v_month = 9) OR 
           (v_HK = 2 AND v_month = 1) OR 
           (v_HK = 3 AND v_month = 5) THEN
           
            -- Nếu ngày trong tháng hợp lệ
            IF v_day <= 30 THEN
                INSERT INTO admin.DANGKY (MASV, MAMM, DIEMTH, DIEMQT, DIEMCK, DIEMTK)
                    VALUES (SYS_CONTEXT('USERENV', 'SESSION_USER'), p_mamm, NULL, NULL, NULL, NULL);

                p_ketqua := SQL%ROWCOUNT;  -- Gán số dòng đã chèn (1 nếu thành công)
                RETURN;
            END IF;
        END IF;
    END IF;

    -- Nếu không thỏa điều kiện, gán kết quả là 0
    p_ketqua := 0;

EXCEPTION
    WHEN OTHERS THEN
        p_ketqua := 0;  -- Gặp lỗi bất kỳ thì trả về 0
END;
/

------------------------------------- CẤP QUYỀN -------------------------------------
-------------------------------------------------------------------------------------

-- SV
GRANT SELECT ON admin.v_momon_sv TO "SV";
GRANT SELECT ON admin.SINHVIEN TO "SV";
GRANT UPDATE (DCHI, DT) ON admin.SINHVIEN TO "SV";
GRANT SELECT, INSERT, UPDATE, DELETE ON admin.DANGKY TO "SV";
GRANT EXECUTE ON admin.P_VIEW_DANGKY_SV TO "SV";
GRANT EXECUTE ON admin.P_UPDATE_SINHVIEN TO "SV";
GRANT EXECUTE ON admin.P_DELETE_DANGKY_SV TO "SV";
GRANT EXECUTE ON admin.P_REGISTER_DANGKY_SV TO "SV";

-- NVCB
GRANT SELECT, UPDATE(DT) ON v_nhanvien_nvcb TO  "NVCB";


-- GV
GRANT NVCB TO "GV";
GRANT SELECT ON admin.v_momon_gv TO "GV";
GRANT SELECT ON admin.SINHVIEN TO "GV";
GRANT SELECT ON admin.DANGKY TO "GV";
GRANT EXECUTE ON ADMIN.P_VIEW_SCORE_STUDENT_OF_CLASS TO GV;

-- NV CTSV
GRANT NVCB TO "NV CTSV";
GRANT SELECT ON admin.v_ds_khoa TO "NV CTSV";
GRANT SELECT, INSERT, UPDATE(MASV, HOTEN, PHAI, NGSINH, DCHI, DT, KHOA), DELETE ON admin.SINHVIEN TO "NV CTSV";

-- NV PDT
GRANT NVCB TO "NV PĐT";
GRANT SELECT, INSERT, UPDATE, DELETE ON admin.v_momon_pdt TO "NV PĐT";
GRANT SELECT, UPDATE (TINHTRANG) ON admin.SINHVIEN TO "NV PĐT";
GRANT SELECT, INSERT, UPDATE, DELETE ON admin.DANGKY TO "NV PĐT";

-- NV PKT
GRANT NVCB TO "NV PKT";
GRANT SELECT, UPDATE ON admin.DANGKY TO "NV PKT";

-- NV TCHC
GRANT NVCB TO "NV TCHC";
GRANT SELECT, UPDATE, INSERT, DELETE ON NHANVIEN TO "NV TCHC";
GRANT select ON admin.v_ds_donvi TO "NV TCHC";

-- TRGDV
GRANT NVCB TO "TRGĐV";
GRANT SELECT ON admin.v_momon_trgdv TO "TRGĐV";
GRANT SELECT ON admin.v_nhanvien_trgđv TO "TRGĐV";
