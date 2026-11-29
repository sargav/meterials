import './TopicItem.css'

export default function TopicItem({ topic, isActive, onSelect }) {
  return (
    <li>
      <button
        type="button"
        className={`topic-item${isActive ? ' topic-item--active' : ''}`}
        aria-pressed={isActive}
        onClick={() => onSelect(topic.id)}
      >
        <span className="topic-item__icon" aria-hidden="true">{topic.icon}</span>
        <span className="topic-item__text">
          <span className="topic-item__title">{topic.title}</span>
          <span className="topic-item__description">{topic.description}</span>
        </span>
      </button>
    </li>
  )
}
