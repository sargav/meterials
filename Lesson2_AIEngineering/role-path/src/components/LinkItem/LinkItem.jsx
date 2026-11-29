import './LinkItem.css'

export default function LinkItem({ link }) {
  return (
    <li>
      <a
        className="link-item"
        href={link.url}
        target="_blank"
        rel="noopener noreferrer"
      >
        <span className="link-item__icon" aria-hidden="true">🔗</span>
        <span className="link-item__text">
          <span className="link-item__title">{link.title}</span>
          <span className="link-item__description">{link.description}</span>
        </span>
      </a>
    </li>
  )
}
