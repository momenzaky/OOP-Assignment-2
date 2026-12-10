using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_1_Assigment
{
    internal class Theoretical_Questions
    {
        #region Theoretical Questions
        #region Question 1
        /*
         a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
        its values is created because a struct is a value type. Modifying the copied variable does not affect the original variable.
        -----------------------------------------------------------------------------------------------------------------------------------
         b) What happens when a Customer variable is copied into another variable and one variable modifies the object ?
         both variables refer to the same object in memory. If one variable modifies the object, the changes will also be visible through the other variabl
         */
        #endregion

        #region Question 2

        /*
         a) Identify at least three problems with this design from an encapsulation perspective.
        All fields are public, so they can be accessed and modified directly from outside the struct.
        There is no validation, so invalid values can be assigned, such as negative weight or delivery fee.
        The data is not protected, which may lead to inconsistent or incorrect shipment information.
        -----------------------------------------------------------------------------------
        b) b) How can private fields and public properties improve this design?
        Private fields protect the data from direct access, while public properties provide controlled access and allow validation before modifying the values. This improves encapsulation, security, and data integrity.
        */




        #endregion
        #endregion
    }
}
