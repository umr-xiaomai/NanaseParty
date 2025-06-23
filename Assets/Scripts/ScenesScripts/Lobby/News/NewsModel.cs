using System.Collections.Generic;

namespace ScenesScripts.Lobby.News
{
    public class NewsHttpModel
    {
        public string status { get; set; }
        public List<NewsModel> msg { get; set; }
    }

    public class NewsModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        /// <summary>
        /// 创建日期
        /// </summary>
        public long CreatedTime { get; set; }

        /// <summary>
        /// 是否置顶
        /// </summary>
        public bool IsPinned { get; set; } = false;

        /// <summary>
        /// 新闻类型（公告/更新/活动等）
        /// </summary>
        public string Category { get; set; } = "announcement";
    }
}