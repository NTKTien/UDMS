-- Tạo các role
CREATE ROLE "NVCB";
CREATE ROLE "GV";
CREATE ROLE "NV PĐT" IDENTIFIED BY pdt2025;
CREATE ROLE "NV PKT" IDENTIFIED BY pkt2025;
CREATE ROLE "NV TCHC";
CREATE ROLE "NV CTSV" IDENTIFIED BY ctsv2025;
CREATE ROLE "TRGĐV" IDENTIFIED BY trgdv2025;
CREATE ROLE "SV";

-- Cài đặt fucntion
-- Function: Xác định học kỳ hiện tại
CREATE OR REPLACE FUNCTION get_current_hk
RETURN NUMBER
IS
   thang NUMBER := TO_NUMBER(TO_CHAR(SYSDATE, 'MM'));
BEGIN
   IF thang BETWEEN 9 AND 12 OR thang = 1 THEN
      RETURN 1;
   ELSIF thang = 2 THEN
      RETURN 2;
   ELSE
      RETURN 3;
   END IF;
END;
/

--Tạo view
-- View: Thông tin nhân viên (ẩn lương, phụ cấp)
CREATE OR REPLACE VIEW vw_nhanvien_info AS
SELECT MANV, HOTEN, PHAI, NGSINH, DT, VAITRO, MADV
FROM NHANVIEN;

-- View: Danh sách sinh viên đang học
CREATE OR REPLACE VIEW vw_sv_danghoc AS
SELECT *
FROM SINHVIEN
WHERE TINHTRANG = 'Đang học';

-- View: Điểm sinh viên theo lớp học phần
CREATE OR REPLACE VIEW vw_diem_sv AS
SELECT DK.MASV, SV.HOTEN, DK.MAMM, DK.DIEMTH, DK.DIEMQT, DK.DIEMCK, DK.DIEMTK
FROM DANGKY DK
JOIN SINHVIEN SV ON DK.MASV = SV.MASV;

-- View: Phân công giảng dạy (bảng MOMON, hiện dòng do chính GV phụ trách)
CREATE OR REPLACE VIEW vw_gv_phancong AS
SELECT *
FROM MOMON
WHERE MAGV = SYS_CONTEXT('USERENV', 'SESSION_USER');

-- View: MOMON trong học kỳ hiện tại trong năm học đang diễn ra 
CREATE OR REPLACE VIEW vw_pdt_momon AS
SELECT *
FROM MOMON
WHERE HK = get_current_hk AND NAM = TO_NUMBER(TO_CHAR(SYSDATE, 'YYYY'));

-- View: TRGĐV xem MOMON các dòng liên quan GV thuộc đơn vị
CREATE OR REPLACE VIEW vw_trgdv_momon AS
SELECT MM.*
FROM MOMON MM JOIN NHANVIEN NV ON MM.MAGV = NV.MANV
WHERE NV.MADV = (SELECT MADV FROM NHANVIEN WHERE MANV = SYS_CONTEXT('USERENV', 'SESSION_USER'));

-- View: Sinh viên được xem danh sách môn mở của khoa
CREATE OR REPLACE VIEW vw_sv_momon AS
SELECT MM.*
FROM MOMON MM JOIN HOCPHAN hp ON MM.MAHP = HP.MAHP
              JOIN SINHVIEN SV ON SV.MASV = SYS_CONTEXT('USERENV', 'SESSION_USER')
WHERE HP.MADV = SV.KHOA;

-- Cấp quyền
-- Cấp quyền cho role "GV"
GRANT SELECT ON vw_gv_phancong TO "GV";
-- Cấp quyền cho role "GV PĐT"
GRANT SELECT, INSERT, UPDATE, DELETE ON vw_pdt_momon TO "NV PĐT";
-- Cấp quyền cho role "TRGĐV"
GRANT SELECT ON vw_trgdv_momon TO "TRGĐV";
-- Cấp quyền cho role "SV"
GRANT SELECT ON vw_sv_momon TO "SV";

-- Cài đặt procedure

-- Cài đặt trigger