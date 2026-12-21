namespace NServiceBus.UniformSession
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Extension methods for <see cref="IUniformSession" />.
    /// </summary>
    public static class UniformSessionExtensions
    {
        /// <summary>
        /// Sends the provided message.
        /// </summary>
        /// <param name="session">The instance of <see cref="IUniformSession" /> to use for the action.</param>
        /// <param name="message">The message to send.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        public static Task Send(this IUniformSession session, object message, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentNullException.ThrowIfNull(message);

            return session.Send(message, new SendOptions(), cancellationToken);
        }

        /// <summary>
        /// Instantiates a message of <typeparamref name="T" /> and sends it.
        /// </summary>
        /// <typeparam name="T">The type of message, usually an interface.</typeparam>
        /// <param name="session">The instance of <see cref="IUniformSession" /> to use for the action.</param>
        /// <param name="messageConstructor">An action which initializes properties of the message.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        /// <remarks>
        /// The message will be sent to the destination configured for <typeparamref name="T" />.
        /// </remarks>
        public static Task Send<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(this IUniformSession session, Action<T> messageConstructor, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentNullException.ThrowIfNull(messageConstructor);

            return session.Send(messageConstructor, new SendOptions(), cancellationToken);
        }

        /// <summary>
        /// Sends the message.
        /// </summary>
        /// <param name="session">The instance of <see cref="IUniformSession" /> to use for the action.</param>
        /// <param name="destination">The address of the destination to which the message will be sent.</param>
        /// <param name="message">The message to send.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        public static Task Send(this IUniformSession session, string destination, object message, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentException.ThrowIfNullOrWhiteSpace(destination);
            ArgumentNullException.ThrowIfNull(message);

            var options = new SendOptions();

            options.SetDestination(destination);

            return session.Send(message, options, cancellationToken);
        }

        /// <summary>
        /// Instantiates a message of type T and sends it to the given destination.
        /// </summary>
        /// <typeparam name="T">The type of message, usually an interface.</typeparam>
        /// <param name="session">The instance of <see cref="IUniformSession" /> to use for the action.</param>
        /// <param name="destination">The destination to which the message will be sent.</param>
        /// <param name="messageConstructor">An action which initializes properties of the message.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        public static Task Send<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(this IUniformSession session, string destination, Action<T> messageConstructor, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentException.ThrowIfNullOrWhiteSpace(destination);
            ArgumentNullException.ThrowIfNull(messageConstructor);

            var options = new SendOptions();

            options.SetDestination(destination);

            return session.Send(messageConstructor, options, cancellationToken);
        }

        /// <summary>
        /// Sends the message back to the current endpoint.
        /// </summary>
        /// <param name="session">Object being extended.</param>
        /// <param name="message">The message to send.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        public static Task SendLocal(this IUniformSession session, object message, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentNullException.ThrowIfNull(message);

            var options = new SendOptions();

            options.RouteToThisEndpoint();

            return session.Send(message, options, cancellationToken);
        }

        /// <summary>
        /// Instantiates a message of type T and sends it back to the current endpoint.
        /// </summary>
        /// <typeparam name="T">The type of message, usually an interface.</typeparam>
        /// <param name="session">Object being extended.</param>
        /// <param name="messageConstructor">An action which initializes properties of the message.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        public static Task SendLocal<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(this IUniformSession session, Action<T> messageConstructor, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentNullException.ThrowIfNull(messageConstructor);

            var options = new SendOptions();

            options.RouteToThisEndpoint();

            return session.Send(messageConstructor, options, cancellationToken);
        }

        /// <summary>
        /// Publish the message to subscribers.
        /// </summary>
        /// <param name="session">The instance of <see cref="IUniformSession" /> to use for the action.</param>
        /// <param name="message">The message to publish.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        public static Task Publish(this IUniformSession session, object message, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentNullException.ThrowIfNull(message);

            return session.Publish(message, new PublishOptions(), cancellationToken);
        }

        /// <summary>
        /// Publish the message to subscribers.
        /// </summary>
        /// <param name="session">The instance of <see cref="IUniformSession" /> to use for the action.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        /// <typeparam name="T">The message type.</typeparam>
        public static Task Publish<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(this IUniformSession session, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);

            return session.Publish<T>(_ => { }, new PublishOptions(), cancellationToken);
        }

        /// <summary>
        /// Instantiates a message of type T and publishes it.
        /// </summary>
        /// <typeparam name="T">The type of message, usually an interface.</typeparam>
        /// <param name="session">The instance of <see cref="IUniformSession" /> to use for the action.</param>
        /// <param name="messageConstructor">An action which initializes properties of the message.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe.</param>
        public static Task Publish<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(this IUniformSession session, Action<T> messageConstructor, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentNullException.ThrowIfNull(messageConstructor);

            return session.Publish(messageConstructor, new PublishOptions(), cancellationToken);
        }
    }
}
