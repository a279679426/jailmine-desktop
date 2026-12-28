using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JailMineSystem.Models
{
    /// <summary>
    /// 消费记录模型类
    /// </summary>
    public class ConsumeLog
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 犯人ID
        /// </summary>
        public int PrisonerId { get; set; }

        /// <summary>
        /// 娱乐项目ID
        /// </summary>
        public int EntertainmentItemId { get; set; }

        /// <summary>
        /// 执行民警ID
        /// </summary>
        public int StaffId { get; set; }

        /// <summary>
        /// 消费积分
        /// </summary>
        public int ConsumeScore { get; set; }

        /// <summary>
        /// 消费前积分
        /// </summary>
        public int BeforeScore { get; set; }

        /// <summary>
        /// 消费后积分
        /// </summary>
        public int AfterScore { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime ConsumeTime { get; set; } = DateTime.Now;
    }
}
