using HM_webapi_7.ModelDto;
using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.AspNetCore.Mvc;

namespace HM_webapi_7.Controllers
{

    [ApiController]
    [Route("api")]
    public class ProductImagesController :ControllerBase
    {
        private readonly IDbServis _dbServis; 
        
        public ProductImagesController(IDbServis _dbServis)
        {
            this._dbServis = _dbServis;
        }


        [HttpPost("add-image")]
        public IActionResult AddImage([FromBody] ProductImageEntityDto image)
        {
            if (_dbServis.AddProductImage(image))
            {
                return Ok(new
                {
                    Status = 200,
                    message = "Image added successfully"
                });
            }
            else
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Failed to add image"
                });
            }
        }

        [HttpDelete("delete-image/{imageId}")]
        public IActionResult DeleteImage(Guid imageId)
        {
            if (_dbServis.DeleteProductImage(imageId))
            {
                return Ok(new
                {
                    Status = 200,
                    message = "Image deleted successfully"
                });
            }
            else
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Failed to delete image"
                });
            }
        }
    }
}
