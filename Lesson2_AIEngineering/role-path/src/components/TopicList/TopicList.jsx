import TopicItem from '../TopicItem/TopicItem.jsx'
import './TopicList.css'

export default function TopicList({ topics, selectedTopicId, onSelect }) {
  return (
    <section className="topic-list">
      <h2 className="topic-list__title">נושאים שיקדמו אותך</h2>
      <ul className="topic-list__items">
        {topics.map((topic) => (
          <TopicItem
            key={topic.id}
            topic={topic}
            isActive={topic.id === selectedTopicId}
            onSelect={onSelect}
          />
        ))}
      </ul>
    </section>
  )
}
