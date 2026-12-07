using FoodStuffs.Model.Data;
using FoodStuffs.Model.Data.Models;
using FoodStuffs.Model.Events;
using FoodStuffs.Model.Events.GroceryItems;
using FoodStuffs.Model.Events.GroceryItems.Models;
using FoodStuffs.Model.Events.Images;
using FoodStuffs.Model.Events.Images.Models;
using FoodStuffs.Model.ImageCompression;
using FoodStuffs.Model.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using VoidCore.Model.Responses.Files;
using Xunit;

namespace FoodStuffs.Test;

public class ImageEventTests
{
    [Fact]
    public async Task GetImage_gets_image_by_id_if_exists()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var image = context.Images
            .Include(a => a.ImageBlob)
            .First();

        var request = new GetImageRequest(image.FileName);

        var result = await new GetImageHandler(context).Handle(request);

        Assert.True(result.IsSuccess);

        var file = result.Value;

        Assert.Equal(image.FileName, file.Name);
        Assert.Equal(Deps.PngBase64String, Convert.ToBase64String(file.Content.AsBytes));
    }

    [Fact]
    public async Task GetImage_fails_if_image_not_foundAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var request = new GetImageRequest("not-exist-image.jpg");

        var result = await new GetImageHandler(context).Handle(request);

        Assert.True(result.IsFailed);
        Assert.Contains(typeof(ImageNotFoundFailure), result.Failures.Select(f => f.GetType()));
    }

    [Fact]
    public async Task SaveImage_creates_a_compressed_image_and_blobAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var recipe = context.Recipes.First(r => r.Name == "Hotdog");

        var myFile = new MemoryStream(Convert.FromBase64String(Deps.PngBase64String));

        var request = new SaveImageRequest(recipe.Id, null, myFile);
        var imageCompressor = new ImageCompressionService(new NullLogger<ImageCompressionService>());

        var indexService = Substitute.For<ISearchIndexService>();

        var result = await new SaveImageHandler(context, new NullLogger<SaveImageHandler>(), imageCompressor, indexService).Handle(request);

        Assert.True(result.IsSuccess);

        var image = context.Images.Include(a => a.ImageBlob).First(a => a.FileName == result.Value.Id);

        Assert.True(myFile.Length > image.ImageBlob.Bytes.Length);
        Assert.Equal(recipe.Id, image.RecipeId);
        Assert.Equal(Deps.Late, image.ModifiedOn);
    }

    [Fact]
    public async Task SaveImage_fails_if_file_is_not_imageAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var recipe = context.Recipes.First(r => r.Name == "Hotdog");

        var myFile = new MemoryStream(new FileContent("my file content").AsBytes);

        var request = new SaveImageRequest(recipe.Id, null, myFile);

        var imageCompressor = new ImageCompressionService(new NullLogger<ImageCompressionService>());

        var indexService = Substitute.For<ISearchIndexService>();

        var result = await new SaveImageHandler(context, new NullLogger<SaveImageHandler>(), imageCompressor, indexService).Handle(request);

        Assert.True(result.IsFailed);
        Assert.Contains("upload-file", result.Failures.Select(f => f.UiHandle));
    }

    [Fact]
    public async Task SaveImage_fails_if_recipe_not_foundAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var myFile = new MemoryStream(new FileContent("my file content").AsBytes);

        var request = new SaveImageRequest(-5, null, myFile);

        var imageCompressor = new ImageCompressionService(new NullLogger<ImageCompressionService>());

        var indexService = Substitute.For<ISearchIndexService>();

        var result = await new SaveImageHandler(context, new NullLogger<SaveImageHandler>(), imageCompressor, indexService).Handle(request);

        Assert.True(result.IsFailed);
        Assert.Contains(typeof(RecipeNotFoundFailure), result.Failures.Select(f => f.GetType()));
    }

    [Fact]
    public async Task DeleteImage_deletes_the_image_and_blobAsync()
    {
        // Due to the way we delete, we need a fresh dbcontext to remove tracked entities.
        await using var context1 = Deps.FoodStuffsContext("delete images success").Seed();

        await using var context = Deps.FoodStuffsContext("delete images success");

        var recipe = context.Recipes
            .Include(r => r.Images)
            .ThenInclude(r => r.ImageBlob)
            .AsNoTracking()
            .First(r => r.Name == "Cheeseburger");

        var image = recipe.Images.First();

        // For testing, we need to pull in all entities so EF can cascade delete.
        // In prod, SQL Server will do the cascading without needing to bring them into memory.
        var _ = context.Images.Include(x => x.ImageBlob).ToList();

        var request = new DeleteImageRequest(image.FileName);

        var indexService = Substitute.For<ISearchIndexService>();

        var result = await new DeleteImageHandler(context, indexService).Handle(request);

        Assert.True(result.IsSuccess);

        Assert.Empty(context.Images.Where(a => a.Id == image.Id).AsNoTracking().ToList());
    }

    [Fact]
    public async Task DeleteImage_fails_if_recipe_not_foundAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var request = new DeleteImageRequest("not-exist-image.jpg");

        var indexService = Substitute.For<ISearchIndexService>();

        var result = await new DeleteImageHandler(context, indexService).Handle(request);

        Assert.True(result.IsFailed);
        Assert.Contains(typeof(ImageNotFoundFailure), result.Failures.Select(f => f.GetType()));
    }

    [Fact]
    public async Task PinImage_pins_image_to_recipeAsync()
    {
        await using var context = Deps.FoodStuffsContext("pin image success").Seed();

        var recipe = context.Recipes
            .Include(r => r.Images)
            .AsNoTracking()
            .First(r => r.Name == "Cheeseburger");

        var image = recipe.Images.First();

        var request = new PinImageRequest(image.FileName);

        var indexService = Substitute.For<ISearchIndexService>();

        var result = await new PinImageHandler(context, indexService).Handle(request);

        Assert.True(result.IsSuccess);

        var pinnedImageFileName = context.Recipes
            .Where(r => r.Id == image.RecipeId)
            .First()?.PinnedImage?.FileName;

        Assert.Equal(image.FileName, pinnedImageFileName);
    }

    [Fact]
    public async Task PinImage_fails_if_image_not_foundAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var request = new PinImageRequest("not-exist-image.jpg");

        var indexService = Substitute.For<ISearchIndexService>();

        var result = await new PinImageHandler(context, indexService).Handle(request);

        Assert.True(result.IsFailed);
        Assert.Contains(typeof(ImageNotFoundFailure), result.Failures.Select(f => f.GetType()));
    }

    [Fact]
    public async Task SaveImage_adds_an_image_to_a_grocery_itemAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var groceryItem = AddGroceryItem(context);

        var myFile = new MemoryStream(Convert.FromBase64String(Deps.PngBase64String));
        var request = new SaveImageRequest(null, groceryItem.Id, myFile);

        var indexService = Substitute.For<ISearchIndexService>();

        var result = await new SaveImageHandler(context, new NullLogger<SaveImageHandler>(), new ImageCompressionService(new NullLogger<ImageCompressionService>()), indexService).Handle(request);

        Assert.True(result.IsSuccess);

        var image = context.Images.Include(a => a.ImageBlob).First(a => a.FileName == result.Value.Id);

        Assert.Equal(groceryItem.Id, image.GroceryItemId);
        Assert.Null(image.RecipeId);
        Assert.NotEmpty(image.ImageBlob.Bytes);
        await indexService.DidNotReceiveWithAnyArgs().UpdateAsync(default, 0, default);
    }

    [Fact]
    public async Task SaveImage_fails_if_grocery_item_not_foundAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var request = new SaveImageRequest(null, -5, new MemoryStream(Convert.FromBase64String(Deps.PngBase64String)));

        var result = await new SaveImageHandler(context, new NullLogger<SaveImageHandler>(), new ImageCompressionService(new NullLogger<ImageCompressionService>()), Substitute.For<ISearchIndexService>()).Handle(request);

        Assert.True(result.IsFailed);
        Assert.Contains(typeof(GroceryItemNotFoundFailure), result.Failures.Select(f => f.GetType()));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SaveImage_fails_unless_exactly_one_owner_is_givenAsync(bool giveBothOwners)
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var recipeId = context.Recipes.First().Id;
        var groceryItemId = AddGroceryItem(context).Id;

        var request = new SaveImageRequest(
            giveBothOwners ? recipeId : null,
            giveBothOwners ? groceryItemId : null,
            new MemoryStream(Convert.FromBase64String(Deps.PngBase64String)));

        var result = await new SaveImageHandler(context, new NullLogger<SaveImageHandler>(), new ImageCompressionService(new NullLogger<ImageCompressionService>()), Substitute.For<ISearchIndexService>()).Handle(request);

        Assert.True(result.IsFailed);
        Assert.Contains("upload-file", result.Failures.Select(f => f.UiHandle));
    }

    [Fact]
    public async Task PinImage_pins_image_to_grocery_itemAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var groceryItem = AddGroceryItem(context);
        var image = groceryItem.Images[1];

        var result = await new PinImageHandler(context, Substitute.For<ISearchIndexService>()).Handle(new PinImageRequest(image.FileName));

        Assert.True(result.IsSuccess);
        Assert.Equal(image.Id, context.GroceryItems.Single(g => g.Id == groceryItem.Id).PinnedImageId);
    }

    [Fact]
    public async Task DeleteImage_deletes_a_grocery_item_image_and_clears_its_pinAsync()
    {
        await using var context = Deps.FoodStuffsContext().Seed();

        var groceryItem = AddGroceryItem(context);
        var image = groceryItem.Images[0];
        groceryItem.PinnedImageId = image.Id;
        await context.SaveChangesAsync();

        var result = await new DeleteImageHandler(context, Substitute.For<ISearchIndexService>()).Handle(new DeleteImageRequest(image.FileName));

        Assert.True(result.IsSuccess);
        Assert.Empty(context.Images.AsNoTracking().Where(i => i.Id == image.Id).ToList());
        Assert.Null(context.GroceryItems.AsNoTracking().Single(g => g.Id == groceryItem.Id).PinnedImageId);
    }

    [Fact]
    public async Task DeleteGroceryItem_removes_its_imagesAsync()
    {
        await using var seedContext = Deps.FoodStuffsContext("delete grocery item images").Seed();
        var groceryItemId = AddGroceryItem(seedContext).Id;

        await using var context = Deps.FoodStuffsContext("delete grocery item images");

        var groceryItem = context.GroceryItems.Include(g => g.Images).AsNoTracking().Single(g => g.Id == groceryItemId);
        var imageIds = groceryItem.Images.Select(i => i.Id).ToList();
        Assert.NotEmpty(imageIds);

        var result = await new DeleteGroceryItemHandler(context, Substitute.For<ISearchIndexService>()).Handle(new DeleteGroceryItemRequest(groceryItemId));

        Assert.True(result.IsSuccess);
        Assert.Empty(context.Images.AsNoTracking().Where(i => imageIds.Contains(i.Id)).ToList());
    }

    private static GroceryItem AddGroceryItem(FoodStuffsContext context)
    {
        var groceryItem = new GroceryItem { Name = "Mustard" };

        for (var i = 1; i <= 2; i++)
        {
            groceryItem.Images.Add(new Image
            {
                FileName = $"grocery-{i}.png",
                ImageBlob = new ImageBlob { Bytes = Convert.FromBase64String(Deps.PngBase64String) },
            });
        }

        context.GroceryItems.Add(groceryItem);
        context.SaveChanges();

        return groceryItem;
    }
}
