using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JailMineSystem.Models
{
    /// <summary>
    /// 积分变更日志模型类
    /// </summary>
    public class ScoreLog
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 犯人ID
        /// </summary>
        public int PrisonerId { get; set; }

        /// <summary>
        /// 操作人ID（民警ID）
        /// </summary>
        public int StaffId { get; set; }

        /// <summary>
        /// 变更前积分
        /// </summary>
        public int BeforeScore { get; set; }

        /// <summary>
        /// 变更后积分
        /// </summary>
        public int AfterScore { get; set; }

        /// <summary>
        /// 变更积分值
        /// </summary>
        public int ChangeScore { get; set; }

        /// <summary>
        /// 变更原因
        /// </summary>
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; } = DateTime.Now;
    }
}
