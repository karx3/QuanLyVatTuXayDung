-- =============================================================
-- QLVLXD - Quản lý cửa hàng vật liệu xây dựng (PostgreSQL 13+)
--
-- Bước 1: tạo database (chạy riêng một lần):
--   CREATE DATABASE qlvlxd ENCODING 'UTF8' TEMPLATE template0;
-- Bước 2: kết nối vào database qlvlxd rồi chạy file này
--   (pgAdmin: Query Tool, F5; hoặc psql: \i QLVLXD.sql).
--
-- Tài khoản mẫu:  admin / admin123  (quản trị)
--                 NV02  / 123456    (nhân viên)
-- Mở khóa tài khoản bị khóa:
--   UPDATE taikhoan SET trangthai = TRUE, solansai = 0 WHERE tendangnhap = 'NV02';
-- =============================================================

SET client_encoding = 'UTF8';
BEGIN;

DROP TABLE IF EXISTS lichsukho, thanhtoan, chitiethoadon, hoadon, chitietnhap, phieunhap,
                     chamcong, taikhoan, hanghoa, loaihang, nhacungcap, khachhang, nhanvien, chucvu
                     CASCADE;

CREATE TABLE chucvu (
    machucvu  VARCHAR(10)  PRIMARY KEY,
    tenchucvu VARCHAR(100) NOT NULL
);

CREATE TABLE nhanvien (
    manv      VARCHAR(10)  PRIMARY KEY,
    tennv     VARCHAR(100) NOT NULL,
    machucvu  VARCHAR(10)  REFERENCES chucvu(machucvu),
    sdt       VARCHAR(15),
    ngaysinh  DATE,
    diachi    VARCHAR(255),
    trangthai BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE taikhoan (
    tendangnhap VARCHAR(20) PRIMARY KEY,
    matkhau     VARCHAR(64) NOT NULL,                  -- SHA-256, chữ thường
    loaitk      VARCHAR(2)  NOT NULL CHECK (loaitk IN ('AD', 'NV')),
    manv        VARCHAR(10) REFERENCES nhanvien(manv),
    trangthai   BOOLEAN NOT NULL DEFAULT TRUE,
    solansai    INT NOT NULL DEFAULT 0
);

CREATE TABLE chamcong (
    id        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    manv      VARCHAR(10) REFERENCES nhanvien(manv),
    ngaycham  TIMESTAMP NOT NULL DEFAULT LOCALTIMESTAMP,
    ghichu    VARCHAR(255)
);

CREATE TABLE khachhang (
    makh   VARCHAR(10)  PRIMARY KEY,
    tenkh  VARCHAR(100) NOT NULL,
    sdt    VARCHAR(15),
    diachi VARCHAR(255)
);

CREATE TABLE nhacungcap (
    mancc  VARCHAR(10)  PRIMARY KEY,
    tenncc VARCHAR(100) NOT NULL,
    sdt    VARCHAR(15),
    diachi VARCHAR(255)
);

CREATE TABLE loaihang (
    maloai  VARCHAR(10)  PRIMARY KEY,
    tenloai VARCHAR(100) NOT NULL
);

CREATE TABLE hanghoa (
    mahh        VARCHAR(20)   PRIMARY KEY,
    tenhh       VARCHAR(150)  NOT NULL,
    maloai      VARCHAR(10)   REFERENCES loaihang(maloai),
    donvitinh   VARCHAR(20),
    giaban      DECIMAL(18,0) NOT NULL,
    soluongton  INT NOT NULL DEFAULT 0,
    muccanhbao  INT NOT NULL DEFAULT 10
);

CREATE TABLE phieunhap (
    mapn     INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ngaynhap TIMESTAMP NOT NULL DEFAULT LOCALTIMESTAMP,
    mancc    VARCHAR(10) REFERENCES nhacungcap(mancc),
    manv     VARCHAR(10) REFERENCES nhanvien(manv),
    tongtien DECIMAL(18,0) NOT NULL DEFAULT 0
);

CREATE TABLE chitietnhap (
    id        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    mapn      INT REFERENCES phieunhap(mapn),
    mahh      VARCHAR(20) REFERENCES hanghoa(mahh),
    soluong   INT NOT NULL,
    dongia    DECIMAL(18,0) NOT NULL,
    thanhtien DECIMAL(18,0) GENERATED ALWAYS AS (soluong * dongia) STORED
);

CREATE TABLE hoadon (
    mahd      INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ngaylap   TIMESTAMP NOT NULL DEFAULT LOCALTIMESTAMP,
    makh      VARCHAR(10) REFERENCES khachhang(makh),
    manv      VARCHAR(10) REFERENCES nhanvien(manv),
    tongtien  DECIMAL(18,0) NOT NULL DEFAULT 0,
    datra     DECIMAL(18,0) NOT NULL DEFAULT 0,
    conlai    DECIMAL(18,0) GENERATED ALWAYS AS (tongtien - datra) STORED,
    trangthai VARCHAR(30) NOT NULL DEFAULT 'Chưa thanh toán'
);

CREATE TABLE chitiethoadon (
    id        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    mahd      INT REFERENCES hoadon(mahd),
    mahh      VARCHAR(20) REFERENCES hanghoa(mahh),
    soluong   INT NOT NULL,
    dongia    DECIMAL(18,0) NOT NULL,
    thanhtien DECIMAL(18,0) GENERATED ALWAYS AS (soluong * dongia) STORED
);

CREATE TABLE thanhtoan (
    id      INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    mahd    INT REFERENCES hoadon(mahd),
    ngaytra TIMESTAMP NOT NULL DEFAULT LOCALTIMESTAMP,
    sotien  DECIMAL(18,0) NOT NULL,
    ghichu  VARCHAR(255)
);

CREATE TABLE lichsukho (
    id           INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    mahh         VARCHAR(20) REFERENCES hanghoa(mahh),
    ngaygd       TIMESTAMP NOT NULL DEFAULT LOCALTIMESTAMP,
    loaigd       VARCHAR(10) NOT NULL CHECK (loaigd IN ('NHAP', 'BAN', 'DIEUCHINH')),
    soluong      INT NOT NULL,
    mathamchieu  INT
);

-- ===== Dữ liệu mẫu =====
INSERT INTO chucvu (machucvu, tenchucvu) VALUES
    ('AD', 'Quản trị'),
    ('NV', 'Nhân viên');

INSERT INTO nhanvien (manv, tennv, machucvu, sdt, diachi) VALUES
    ('NV01', 'Nguyễn Văn Quản', 'AD', '0900000001', 'Cần Thơ'),
    ('NV02', 'Trần Thị Bán',    'NV', '0900000002', 'An Giang');

INSERT INTO taikhoan (tendangnhap, matkhau, loaitk, manv) VALUES
    ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'AD', 'NV01'),
    ('NV02',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'NV', 'NV02');

INSERT INTO loaihang (maloai, tenloai) VALUES
    ('CAT', 'Cát'),
    ('GCH', 'Gạch'),
    ('ONN', 'Ống nước'),
    ('NS',  'Sơn nước');

INSERT INTO hanghoa (mahh, tenhh, maloai, donvitinh, giaban, soluongton, muccanhbao) VALUES
    ('CAT01', 'Cát loại 1',   'CAT', 'Khối', 300000, 20,  5),
    ('GCH04', 'Gạch thẻ lọt', 'GCH', 'Viên', 980,    500, 100),
    ('ONN01', 'Ống nước 21',  'ONN', 'Ống',  7810,   60,  10),
    ('NS03',  'Sơn Jotun',    'NS',  'Hộp',  570000, 8,   10);

INSERT INTO khachhang (makh, tenkh, sdt, diachi) VALUES
    ('KH01', 'Khách lẻ A',     '0900000011', 'Long Xuyên'),
    ('KH02', 'Khách lẻ B',     '0900000012', 'Cần Thơ'),
    ('KH03', 'Công trình C',   '0900000013', 'Vĩnh Long');

INSERT INTO nhacungcap (mancc, tenncc, sdt, diachi) VALUES
    ('NCC01', 'Công ty VLXD An Phát', '0710000000', 'Cần Thơ');

COMMIT;
