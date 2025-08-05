namespace GreetingLibrary
{
    /// <summary>
    /// 인사말을 생성하는 헬퍼 클래스
    /// </summary>
    public static class GreetingHelper
    {
        /// <summary>
        /// name 파라미터를 받아 인사말을 생성합니다.
        /// </summary>
        /// <param name="name">인사할 대상 이름</param>
        /// <returns>"Hello, {name}!" 형식의 문자열</returns>
        public static string GetGreeting(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Hello!";
            }
            return $"Hello, {name}!";
        }
    }
}
