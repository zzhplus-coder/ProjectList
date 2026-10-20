using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Billing
{
    public static class Calculator
    {
        /// <summary>
        /// 计算税额
        /// </summary>
        /// <param name="subtotal">总金额</param>
        /// <param name="taxRate">税率</param>
        /// <returns></returns>
        public static double CalculateTax(double subtotal, double taxRate = 0.08)
        {
            return subtotal * taxRate;
        }

        /// <summary>
        /// 计算税后金额
        /// </summary>
        /// <param name="subtotal">税前总金额</param>
        /// <param name="tax">税额</param>
        /// <returns></returns>
        public static double CalculateTotal(double subtotal, double tax)
        {
            return subtotal + tax;
        }
    }
}