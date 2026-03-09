//Task1
//What if we need to add 5 more resources (Wood, Iron, etc.)?
public Text crystalText;
public Text foodText;
public Text goldText;

void ResourceUpdater(Text resource, int amount)
{
    resource.Text = "Amount" + amount.ToString();
}

//Task 2
//What if the audio logic changes (e.g., adding pitch variations)?

void AudioLogic(AudioClip clipToPlay)
{
    AudioSource audio = GetComponent<AudioSource>();
    audio.clip = clipToPlay;
    audio.Play();
}

void Jump()
{
    AudioLogic(JumpSound);
    rb.velocity = Vector2.up * jumpForce;
}
void Shoot()
{
    AudioLogic(ShootSound);
    Instantiate(bullet);
}

//Task 3 
//What if we add an invulnerability mechanic later?
int TakePhysicalDamage(int amount)
{
    return amount;
}
int TakeMagicDamage(int amount)
{
    return amount;
}

void HealtSytem(int damageType)
{
    health -= damageType;
    if (health < 0) health = 0;
    Debug.Log("Health: " + health);
}
