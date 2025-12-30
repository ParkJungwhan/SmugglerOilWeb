# 프로젝트 선언
 Blazor C# Web 으로 생성된 유가정보 이력 확인 사이트를 개발.
- 빌드, 커밋 직접하지 않기.
- codex의 output log는 한글로.
- 진행일자별 log를 로그파일로 남겨야 한다.

## Tasks
- [x] 초기 프로젝트 생성
- [x] Dapper(PostgreSQL) 라이브러리 설정
- [x] DB(PostgreSQL) 연결 설정
- [x] ApiController 생성하여 DB에 'select now()' 쿼리를 호출하여 datetimeoffset 데이터 받아오는 기본 get Test API 생성
- [x] 사용자 계정 생성(가입) 화면 개발
- [ ] 사용자 계정 생성(가입) 로직 및 DB 개발
- [ ] 계정 로그인 화면 개발
- [ ] (계속)