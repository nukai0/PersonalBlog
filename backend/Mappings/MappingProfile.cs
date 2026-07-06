using AutoMapper;
using backend.Documents;
using backend.DTOs.CommentDto;
using backend.DTOs.PostDto;
using backend.DTOs.PostLikeDto;
using backend.DTOs.SubscriptionDto;
using backend.Models;

namespace backend.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<PostCreateDto, Post>();
        CreateMap<PostUpdateDto, Post>();
        CreateMap<Post, PostResponseDto>()
            .ForMember(dest => dest.AuthorId,
                opt => opt.MapFrom(src => src.Author.Id))
            .ForMember(dest => dest.AuthorName,
                opt => opt.MapFrom(src => src.Author.Username))
            .ForMember(dest => dest.AuthorAvatar,
                opt => opt.MapFrom(src => src.Author.AvatarPath))
            .ForMember(dest => dest.LikesCount,
                opt => opt.MapFrom(src => src.Likes.Count))
            .ForMember(dest => dest.CommentsCount,
                opt => opt.MapFrom(src => src.Comments.Count));

        CreateMap<Post, PostDocument>()
            .ForMember(dest => dest.AuthorId,
                opt => opt.MapFrom(src => src.Author.Id))
            .ForMember(dest => dest.AuthorName,
                opt => opt.MapFrom(src => src.Author.Username))
            .ForMember(dest => dest.AuthorAvatar,
                opt => opt.MapFrom(src => src.Author.AvatarPath))
            .ForMember(dest => dest.LikesCount,
                opt => opt.MapFrom(src => src.Likes.Count))
            .ForMember(dest => dest.CommentsCount,
                opt => opt.MapFrom(src => src.Comments.Count));

        CreateMap<CommentCreateDto, Comment>();
        CreateMap<Comment, CommentResponseDto>()
            .ForMember(dest => dest.AuthorName,
                opt => opt.MapFrom(src => src.User.Username))
            .ForMember(dest => dest.AuthorAvatar,
                opt => opt.MapFrom(src => src.User.AvatarPath));

        CreateMap<PostLike, PostLikeResponseDto>()
            .ForMember(dest => dest.UserName,
                opt => opt.MapFrom(src => src.User.Username));

        CreateMap<Subscription, SubscriptionResponseDto>()
            .ForMember(dest => dest.SubscriberName,
                opt => opt.MapFrom(src => src.Subscriber.Username))
            .ForMember(dest => dest.SubscriberAvatar,
                opt => opt.MapFrom(src => src.Subscriber.AvatarPath))
            .ForMember(dest => dest.AuthorName,
                opt => opt.MapFrom(src => src.Author.Username))
            .ForMember(dest => dest.AuthorAvatar,
                opt => opt.MapFrom(src => src.Author.AvatarPath));
    }
}