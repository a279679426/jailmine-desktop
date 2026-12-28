using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JailMineSystem.Models
{
    /// <summary>
    /// 监狱模型类
    /// </summary>
    public class Prison
    {
        /// <summary>
        /// 监狱ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 监狱名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 监狱地址
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// 监狱容量
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }
    }
}
