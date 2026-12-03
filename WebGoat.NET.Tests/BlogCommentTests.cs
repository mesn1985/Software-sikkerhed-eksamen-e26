using WebGoat.NET.DomainPrimitives;

namespace WebGoat.NET.Tests
{
    public class BlogCommentTests
    {
        [Theory]
        [InlineData("Glæder mig til de nye oste!")]
        [InlineData("Kommer de på lager i dag? (spørger for en kollega)")]
        [InlineData("Pris: 120 kr. - 10% rabat")]
        public void ValidComment_IsAccepted(string input)
        {
            var comment = new BlogComment(input);

            Assert.Equal(input, comment.Value);
        }

        [Fact]
        public void SurroundingWhitespace_IsTrimmed()
        {
            var comment = new BlogComment("  Hej  ");

            Assert.Equal("Hej", comment.Value);
        }

        [Fact]
        public void CommentAtMaxLength_IsAccepted()
        {
            var input = new string('a', BlogComment.MaxInputLength);

            var comment = new BlogComment(input);

            Assert.Equal(BlogComment.MaxInputLength, comment.Value.Length);
        }

        [Fact]
        public void CommentOverMaxLength_IsRejected()
        {
            var input = new string('a', BlogComment.MaxInputLength + 1);

            Assert.Throws<ArgumentException>(() => new BlogComment(input));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void EmptyComment_IsRejected(string? input)
        {
            Assert.Throws<ArgumentException>(() => new BlogComment(input));
        }

        [Theory]
        [InlineData("<script>alert(1)</script>")]
        [InlineData("<img src=x onerror=alert(document.cookie)>")]
        [InlineData("Now <b>That</b> is cool!")]
        public void CommentWithHtmlOrScript_IsRejected(string input)
        {
            Assert.Throws<ArgumentException>(() => new BlogComment(input));
        }
    }
}
