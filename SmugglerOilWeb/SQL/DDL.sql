return

-- DB연결 설정을 위한 초기 세팅
-- Database : SmugglerOil 
--계정생성
create user oiluser with password 'vhfdhvltm1!';
-- oiluser, 폴오피스1!

select * from pg_user
-- 여기서 계정 정상 생성됐는지 확인

--------
-- Table들을 정의해야함
-- 1. 계정관련 table
-- 2. 