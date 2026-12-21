namespace NServiceBus.UniformSession
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// A uniform session which unifies the common operations of message session and handler context.
    /// </summary>
    public interface IUniformSession
    {
        /// <summary>
        /// Sends the provided message.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <param name="options">The options for the send.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        [RequiresUnreferencedCode("When trimming is enabled, routing a message using its runtime type cannot be statically analyzed by the trimmer. Use the generic overload or, when the message type is not known at compile time, the overload accepting an explicit Type.")]
        Task Send(object message, SendOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sends the provided message.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <param name="options">The options for the send.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        [OverloadResolutionPriority(-1)]
        Task Send<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(T message, SendOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Instantiates a message of type T and sends it.
        /// </summary>
        /// <typeparam name="T">The type of message, usually an interface.</typeparam>
        /// <param name="messageConstructor">An action which initializes properties of the message.</param>
        /// <param name="options">The options for the send.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        Task Send<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(Action<T> messageConstructor, SendOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Publish the message to subscribers.
        /// </summary>
        /// <param name="message">The message to publish.</param>
        /// <param name="options">The options for the publish.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        [RequiresUnreferencedCode("When trimming is enabled, routing a message using its runtime type cannot be statically analyzed by the trimmer. Use the generic overload or, when the message type is not known at compile time, the overload accepting an explicit Type.")]
        Task Publish(object message, PublishOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Publish the message to subscribers.
        /// </summary>
        /// <param name="message">The message to publish.</param>
        /// <param name="options">The options for the publish.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        [OverloadResolutionPriority(-1)]
        Task Publish<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(T message, PublishOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Instantiates a message of type T and publishes it.
        /// </summary>
        /// <typeparam name="T">The type of message, usually an interface.</typeparam>
        /// <param name="messageConstructor">An action which initializes properties of the message.</param>
        /// <param name="publishOptions">Specific options for this event.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        Task Publish<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(Action<T> messageConstructor, PublishOptions publishOptions, CancellationToken cancellationToken = default);
    }
}
