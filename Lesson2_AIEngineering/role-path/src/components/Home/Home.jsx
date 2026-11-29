import { useState } from 'react'
import data from '../../data/rolesData.json'
import RoleSelector from '../RoleSelector/RoleSelector.jsx'
import TopicList from '../TopicList/TopicList.jsx'
import LinkList from '../LinkList/LinkList.jsx'
import './Home.css'

export default function Home() {
  const [selectedRoleId, setSelectedRoleId] = useState('')
  const [selectedTopicId, setSelectedTopicId] = useState(null)

  const role = data.roles.find((r) => r.id === selectedRoleId)
  const topic = role?.topics.find((t) => t.id === selectedTopicId)

  function handleRoleSelect(roleId) {
    setSelectedRoleId(roleId)
    setSelectedTopicId(null)
  }

  // Clicking the selected topic again deselects it.
  function handleTopicSelect(topicId) {
    setSelectedTopicId((current) => (current === topicId ? null : topicId))
  }

  return (
    <main className="home">
      <h1 className="home__title">מסלול התקדמות מקצועי</h1>
      <RoleSelector
        roles={data.roles}
        selectedRoleId={selectedRoleId}
        onSelect={handleRoleSelect}
      />
      {role && (
        <TopicList
          topics={role.topics}
          selectedTopicId={selectedTopicId}
          onSelect={handleTopicSelect}
        />
      )}
      {topic && <LinkList topic={topic} />}
    </main>
  )
}
