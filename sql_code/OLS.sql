--Bật OLS nếu chưa bật
ALTER SESSION SET CONTAINER = pdbqldlnb;

BEGIN
  -- Cấu hình OLS nếu chưa có
  BEGIN
    LBACSYS.CONFIGURE_OLS;
  EXCEPTION
    WHEN OTHERS THEN
      IF SQLCODE = -12430 THEN
        -- OLS đã được cấu hình rồi, bỏ qua
        NULL;
      ELSE
        RAISE;
      END IF;
  END;

  -- Bật OLS nếu chưa bật
  BEGIN
    LBACSYS.OLS_ENFORCEMENT.ENABLE_OLS;
  EXCEPTION
    WHEN OTHERS THEN
      IF SQLCODE = -12431 THEN
        -- OLS đã bật rồi, bỏ qua
        NULL;
      ELSE
        RAISE;
      END IF;
  END;
END;
/

-- Restart lại 
ALTER PLUGGABLE DATABASE PDBQLDLNB CLOSE IMMEDIATE;
ALTER PLUGGABLE DATABASE PDBQLDLNB OPEN;

ALTER SESSION SET CONTAINER = pdbqldlnb;
ALTER SESSION SET CURRENT_SCHEMA = admin;

--Tạo bảng THONGBAO để chứa thông báo
CREATE TABLE THONGBAO (
  ID NUMBER PRIMARY KEY,
  NOIDUNG VARCHAR2(4000),
  ROWLABEL NUMBER
);

-- Cấp quyền select trên bảng thông báo cho tất cả user
CREATE OR REPLACE PROCEDURE p_cap_quyen_thongbao_cho_user IS
    v_sql VARCHAR2(1000);
BEGIN
    -- Cấp quyền cho sinh viên
    FOR sv IN (SELECT masv AS username FROM admin.sinhvien) LOOP
        BEGIN
            v_sql := 'GRANT SELECT ON admin.THONGBAO TO "' || sv.username || '"';
            EXECUTE IMMEDIATE v_sql;
        EXCEPTION
            WHEN OTHERS THEN
                DBMS_OUTPUT.PUT_LINE('Lỗi cấp quyền cho SV ' || sv.username || ': ' || SQLERRM);
        END;
    END LOOP;

    -- Cấp quyền cho nhân viên
    FOR nv IN (SELECT manv AS username FROM admin.nhanvien) LOOP
        BEGIN
            v_sql := 'GRANT SELECT ON admin.THONGBAO TO "' || nv.username || '"';
            EXECUTE IMMEDIATE v_sql;
        EXCEPTION
            WHEN OTHERS THEN
                DBMS_OUTPUT.PUT_LINE('Lỗi cấp quyền cho NV ' || nv.username || ': ' || SQLERRM);
        END;
    END LOOP;
END;
/

exec p_cap_quyen_thongbao_cho_user;

--u8 (Nhân viên có thể đọc thông báo về Hành chính tại cơ sở 1)
GRANT SELECT ON admin.THONGBAO TO NV00000731;


--Chuyển sang CDB$root để cấp quyền cho sys
ALTER SESSION SET CONTAINER =CDB$root;
GRANT INHERIT PRIVILEGES ON USER SYS TO LBACSYS CONTAINER=ALL;

--Chuyển lại pdbqldlnb
ALTER SESSION SET CONTAINER = pdbqldlnb;
ALTER SESSION SET CURRENT_SCHEMA = admin;

--Đăng nhập vào tài khoản lbacsys cài OLS
-- 1. TẠO CHÍNH SÁCH OLS
BEGIN
  SA_SYSDBA.CREATE_POLICY(
    policy_name     => 'THONGBAO_OLS',
    column_name     => 'ROWLABEL',
    default_options => 'READ_CONTROL'
  );
END;
/

-- 2. TẠO LEVEL (MỨC BẢO MẬT)
BEGIN
  sa_components.create_level('THONGBAO_OLS', 7000, 'SV', 'Sinh vien');
  sa_components.create_level('THONGBAO_OLS', 8000, 'NV', 'Nhan vien');
  sa_components.create_level('THONGBAO_OLS', 9000, 'TDU', 'Truong don vi');
END;
/

-- 3. TẠO COMPARTMENT (PHÒNG BAN / BỘ MÔN)
BEGIN
  sa_components.create_compartment('THONGBAO_OLS', 10, 'TOAN', 'Toan');
  sa_components.create_compartment('THONGBAO_OLS', 20, 'LY', 'Ly');
  sa_components.create_compartment('THONGBAO_OLS', 30, 'HOA', 'Hoa');
  sa_components.create_compartment('THONGBAO_OLS', 40, 'HC', 'Hanh chinh');
END;
/

-- 4. TẠO GROUP (CƠ SỞ)
BEGIN
  sa_components.create_group('THONGBAO_OLS', 1, 'CS1', 'Co so 1', NULL);
  sa_components.create_group('THONGBAO_OLS', 2, 'CS2', 'Co so 2', NULL);
END;
/

-- 5. TẠO NHÃN ĐỂ GÁN CHO DỮ LIỆU THÔNG BÁO
BEGIN
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2000, 'TDU');
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2010, 'NV');
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2020, 'SV');
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2030, 'SV:HOA:CS1');
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2040, 'SV:HOA:CS2');
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2050, 'SV:HOA:CS1,CS2');
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2060, 'SV::CS1,CS2');
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2070, 'TDU:HOA:CS1');
  SA_LABEL_ADMIN.CREATE_LABEL('THONGBAO_OLS', 2080, 'TDU:HOA:CS1,CS2');
END;
/

--6.Áp dụng policy lên bảng THONGBAO
BEGIN
  SA_POLICY_ADMIN.APPLY_TABLE_POLICY(
    policy_name    => 'THONGBAO_OLS',
    schema_name    => 'ADMIN',
    table_name     => 'THONGBAO',
    table_options  => 'READ_CONTROL'  
  );
END;
/

-- 7. GÁN NHÃN CHO CÁC DÒNG THÔNG BÁO
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (1, 'Thông báo gửi tất cả trưởng đơn vị', 2000);
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (2, 'Thông báo gửi tất cả nhân viên', 2010);
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (3, 'Thông báo gửi tất cả sinh viên', 2020);
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (4, 'Thông báo gửi sinh viên Hóa tại CS1', 2030);
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (5, 'Thông báo gửi sinh viên Hóa tại CS2', 2040);
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (6, 'Thông báo gửi sinh viên Hóa tại cả 2 cơ sở', 2050);
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (7, 'Thông báo gửi toàn bộ sinh viên tại cả 2 cơ sở', 2060);
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (8, 'Thông báo gửi trưởng khoa Hóa tại CS1', 2070);
INSERT INTO admin.THONGBAO (ID, NOIDUNG, ROWLABEL) VALUES (9, 'Thông báo gửi trưởng khoa Hóa tại cả CS1 và CS2', 2080);

-- 8. GÁN NHÃN CHO NGƯỜI DÙNG
BEGIN
  -- U1: Trưởng đơn vị có thể đọc toàn bộ thông báo
  SA_USER_ADMIN.SET_USER_LABELS(
    policy_name     => 'THONGBAO_OLS',
    user_name       => 'NV00000756',
    max_read_label  => 'TDU:TOAN,LY,HOA,HC:CS1,CS2',
    max_write_label => 'TDU:TOAN,LY,HOA,HC:CS1,CS2'
  );

  -- U2: Trưởng đơn vị phụ trách khoa Hóa tại cơ sở 2
  SA_USER_ADMIN.SET_USER_LABELS(
    policy_name     => 'THONGBAO_OLS',
    user_name       => 'NV00000758',
    max_read_label  => 'TDU:HOA:CS2',
    max_write_label => 'TDU:HOA:CS2'
  );

  -- U3: Trưởng đơn vị phụ trách khoa Lý tại cơ sở 2
  SA_USER_ADMIN.SET_USER_LABELS(
    policy_name     => 'THONGBAO_OLS',
    user_name       => 'NV00000759',
    max_read_label  => 'TDU:LY:CS2',
    max_write_label => 'TDU:LY:CS2'
  );

  -- U4: Nhân viên thuộc khoa Hóa tại cơ sở 2
  SA_USER_ADMIN.SET_USER_LABELS(
    policy_name     => 'THONGBAO_OLS',
    user_name       => 'NV00000036',
    max_read_label  => 'NV:HOA:CS2',
    max_write_label => 'NV:HOA:CS2'
  );

  -- U5: Sinh viên khoa Hóa tại cơ sở 2
  SA_USER_ADMIN.SET_USER_LABELS(
    policy_name     => 'THONGBAO_OLS',
    user_name       => 'SV00000001',
    max_read_label  => 'SV:HOA:CS2',
    max_write_label => 'SV:HOA:CS2'
  );

  -- U6: Trưởng đơn vị phụ trách Hành chính (HC) ở cả 2 cơ sở
  SA_USER_ADMIN.SET_USER_LABELS(
    policy_name     => 'THONGBAO_OLS',
    user_name       => 'NV00000766',
    max_read_label  => 'TDU:HC:CS1,CS2',
    max_write_label => 'TDU:HC:CS1,CS2'
  );

  -- U7: Nhân viên có thể đọc toàn bộ thông báo dành cho nhân viên
  SA_USER_ADMIN.SET_USER_LABELS(
    policy_name     => 'THONGBAO_OLS',
    user_name       => 'NV00000001',
    max_read_label  => 'NV:TOAN,LY,HOA,HC:CS1,CS2',
    max_write_label => 'NV:TOAN,LY,HOA,HC:CS1,CS2'
  );

  -- U8: Nhân viên có thể đọc thông báo về hành chính tại cơ sở 1
  SA_USER_ADMIN.SET_USER_LABELS(
    policy_name     => 'THONGBAO_OLS',
    user_name       => 'NV00000731',
    max_read_label  => 'NV:HC:CS1',
    max_write_label => 'NV:HC:CS1'
  );
END;

----đăng nhập vào các tài khoản để test OLS đã cài
--SELECT * FROM ADMIN.THONGBAO;




