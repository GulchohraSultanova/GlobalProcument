using GlobalProcurement.Application.Dtos.Products;
using GlobalProcurement.Application.Dtos.WishlistItem;
using GlobalProcurement.Domain.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Wishlist
{
    public class CreateWishListDto
    {



        public List<CreateWishlistItemDto>? Items { get; set; }

    }
}
