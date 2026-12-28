using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JailMineSystem.Models
{
    /// <summary>
    /// 管理员模型类
    /// </summary>
    public class Administrator
    {
        /// <summary>
        /// 管理员ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 密码（加密存储）
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 所属监狱ID
        /// </summary>
        public int PrisonId { get; set; }

        /// <summary>
        /// 是否为超级管理员
        /// </summary>
        public int IsSuperAdmin { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLoginTime { get; set; }
    }
}
