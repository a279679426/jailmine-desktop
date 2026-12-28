using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JailMineSystem.Models
{
    /// <summary>
    /// 犯人模型类
    /// </summary>
    public class Prisoner
    {
        /// <summary>
        /// 犯人ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 犯人编号
        /// </summary>
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// 犯人姓名
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 所属监狱ID
        /// </summary>
        public int PrisonId { get; set; }

        /// <summary>
        /// 当前积分
        /// </summary>
        public int Score { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 是否透支
        /// </summary>
        public bool IsOverdraft => Score < 0;
    }
}
